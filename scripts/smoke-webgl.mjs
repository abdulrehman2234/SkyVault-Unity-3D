// Headless-Chrome smoke test for the WebGL build.
// Usage: node scripts/smoke-webgl.mjs [url] [screenshot.png] [timeoutSeconds]
//   e.g. node scripts/smoke-webgl.mjs http://localhost:8080/ Builds/smoke-menu.png 120
//
// Loads the page in headless Chrome (software WebGL), waits for the Unity loader
// to finish, captures a screenshot and reports every console message/exception.
// Needs Node 22+ (built-in WebSocket) and Chrome or Edge installed.
import { spawn } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

const url = process.argv[2] || 'http://localhost:8080/';
const shot = process.argv[3] || path.join(process.cwd(), 'Builds', 'smoke-menu.png');
const timeoutSec = Number(process.argv[4] || 120);

const candidates = [
  process.env.CHROME_PATH,
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe',
  'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe',
  'C:\\Program Files\\Microsoft\\Edge\\Application\\msedge.exe',
  '/usr/bin/google-chrome',
  '/usr/bin/chromium',
  '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
].filter(Boolean);
const chrome = candidates.find((p) => fs.existsSync(p));
if (!chrome) {
  console.error('Chrome/Edge not found. Set CHROME_PATH.');
  process.exit(2);
}

const profile = fs.mkdtempSync(path.join(os.tmpdir(), 'skyvault-smoke-'));
const args = [
  '--headless=new',
  '--no-first-run',
  '--no-default-browser-check',
  '--disable-extensions',
  '--enable-unsafe-swiftshader',
  '--use-angle=swiftshader',
  '--ignore-gpu-blocklist',
  '--autoplay-policy=no-user-gesture-required',
  '--window-size=1280,720',
  '--remote-debugging-port=0',
  `--user-data-dir=${profile}`,
  'about:blank',
];
const child = spawn(chrome, args, { stdio: 'ignore' });

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));
async function waitForDevtools() {
  const portFile = path.join(profile, 'DevToolsActivePort');
  for (let i = 0; i < 100; i++) {
    if (fs.existsSync(portFile)) {
      const [port] = fs.readFileSync(portFile, 'utf8').trim().split(/\r?\n/);
      if (port) return Number(port);
    }
    await sleep(150);
  }
  throw new Error('Chrome did not open the DevTools port');
}

let exitCode = 1;
let ws;
try {
  const port = await waitForDevtools();
  const targets = await (await fetch(`http://127.0.0.1:${port}/json/list`)).json();
  const page = targets.find((t) => t.type === 'page');
  ws = new WebSocket(page.webSocketDebuggerUrl);
  await new Promise((res, rej) => { ws.onopen = res; ws.onerror = rej; });

  let nextId = 1;
  const pending = new Map();
  const consoleLines = [];
  const errors = [];
  ws.onmessage = (ev) => {
    const msg = JSON.parse(ev.data);
    if (msg.id) {
      const p = pending.get(msg.id);
      if (p) { pending.delete(msg.id); p(msg); }
      return;
    }
    if (msg.method === 'Runtime.consoleAPICalled') {
      const text = msg.params.args.map((a) => a.value ?? a.description ?? a.type).join(' ');
      const line = `[console.${msg.params.type}] ${text}`;
      consoleLines.push(line);
      if (msg.params.type === 'error') errors.push(line);
    } else if (msg.method === 'Runtime.exceptionThrown') {
      const d = msg.params.exceptionDetails;
      const line = `[exception] ${d.text} ${d.exception?.description ?? ''}`.trim();
      consoleLines.push(line);
      errors.push(line);
    } else if (msg.method === 'Log.entryAdded') {
      const e = msg.params.entry;
      const line = `[log.${e.level}] ${e.text}${e.url ? ' (' + e.url + ')' : ''}`;
      consoleLines.push(line);
      if (e.level === 'error') errors.push(line);
    }
  };
  const send = (method, params = {}) => new Promise((resolve, reject) => {
    const id = nextId++;
    pending.set(id, (m) => (m.error ? reject(new Error(`${method}: ${m.error.message}`)) : resolve(m.result)));
    ws.send(JSON.stringify({ id, method, params }));
  });
  const evaluate = async (expression) => {
    const r = await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
    return r.result?.value;
  };

  await send('Runtime.enable');
  await send('Log.enable');
  await send('Page.enable');
  await send('Emulation.setDeviceMetricsOverride', { width: 1280, height: 720, deviceScaleFactor: 1, mobile: false });
  await send('Page.navigate', { url });

  const started = Date.now();
  let state = null;
  let loadedAt = null;
  while (Date.now() - started < timeoutSec * 1000) {
    await sleep(1500);
    try {
      state = await evaluate(`(() => {
        const c = document.querySelector('#unity-canvas');
        const bar = document.querySelector('#unity-loading-bar');
        const prog = document.querySelector('#unity-progress-bar-full');
        const warning = document.querySelector('#unity-warning');
        return {
          title: document.title,
          readyState: document.readyState,
          hasCanvas: !!c,
          canvasSize: c ? c.width + 'x' + c.height : null,
          loadingVisible: bar ? getComputedStyle(bar).display !== 'none' : null,
          progress: prog ? prog.style.width : null,
          warning: warning ? warning.innerText.trim() : null,
          unityReady: !!(window.unityInstance || window.__skyvaultReady || (bar && getComputedStyle(bar).display === 'none')),
          status: document.querySelector('#unity-loading-status')?.innerText || null,
        };
      })()`);
    } catch (e) {
      state = { evalError: String(e) };
    }
    if (state?.warning) errors.push(`[banner] ${state.warning}`);
    if (state?.unityReady) { loadedAt = Date.now() - started; break; }
  }

  // Give the first rendered frames a moment to settle before the screenshot.
  await sleep(4000);
  const shotData = await send('Page.captureScreenshot', { format: 'png' });
  fs.mkdirSync(path.dirname(shot), { recursive: true });
  fs.writeFileSync(shot, Buffer.from(shotData.data, 'base64'));

  const finalState = await evaluate(`(() => {
    const c = document.querySelector('#unity-canvas');
    let nonBlack = null;
    try {
      const gl = c.getContext('webgl2') || c.getContext('webgl');
      if (gl) {
        const w = 64, h = 36, px = new Uint8Array(w * h * 4);
        // Sample the center region of the canvas framebuffer.
        gl.readPixels((c.width - w) >> 1, (c.height - h) >> 1, w, h, gl.RGBA, gl.UNSIGNED_BYTE, px);
        let lit = 0;
        for (let i = 0; i < px.length; i += 4) if (px[i] + px[i + 1] + px[i + 2] > 30) lit++;
        nonBlack = Math.round((lit / (w * h)) * 100) + '%';
      }
    } catch (e) { nonBlack = 'err: ' + e.message; }
    return { title: document.title, canvasSize: c ? c.width + 'x' + c.height : null, nonBlack };
  })()`);

  console.log('URL          :', url);
  console.log('Chrome       :', chrome);
  console.log('Loaded       :', loadedAt !== null ? `yes (${(loadedAt / 1000).toFixed(1)}s)` : `NO (timeout ${timeoutSec}s)`);
  console.log('Page state   :', JSON.stringify(finalState));
  console.log('Screenshot   :', shot);
  console.log(`Console lines: ${consoleLines.length}, errors: ${errors.length}`);
  for (const line of consoleLines) console.log('  ' + line.slice(0, 500));
  if (errors.length) {
    console.log('ERRORS:');
    for (const e of errors) console.log('  ' + e.slice(0, 500));
  }
  if (loadedAt !== null && errors.length === 0) exitCode = 0;
} catch (e) {
  console.error('Smoke test failed:', e.message || e);
} finally {
  try { ws?.close(); } catch {}
  try { child.kill(); } catch {}
  await sleep(500);
  try { fs.rmSync(profile, { recursive: true, force: true }); } catch {}
  process.exit(exitCode);
}
