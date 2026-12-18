# Deploying SkyVault (GitHub Pages + itch.io)

Everything below assumes the WebGL build support module is installed for **Unity 6000.3.26f1** (Unity Hub > Installs > 6000.3.26f1 > Add modules > **WebGL Build Support**).

## 1. Build once

Close the Unity Editor (a batch build needs exclusive access to the project), then from the project root:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\deploy-web.ps1
```

The script:

1. Runs the WebGL build into `Builds\WebGL` (`index.html` at the folder root).
2. Creates `Builds\SkyVault-WebGL-itch.zip` (same files, zipped with `index.html` at the zip root).
3. Pushes a fresh build commit to the `gh-pages` branch on `origin`.

You can also build from inside Unity with **SkyVault > Build WebGL**.

> Web build settings applied by the builder: product name `SkyVault`, 1280x720 default canvas, **Brotli** compression with **Decompression Fallback** enabled, threads disabled. That combination works on static hosts that do not send custom `Content-Encoding` / COOP / COEP headers.

---

## 2. GitHub Pages

### One-time setup (enable Pages)

After the first `gh-pages` push:

1. Open https://github.com/abdulrehman2234/SkyVault-Unity-3D/settings/pages
2. Under **Build and deployment**:
   - **Source:** `Deploy from a branch`
   - **Branch:** `gh-pages` / `/ (root)`
3. Click **Save** and wait 1-3 minutes.

The game is then live at:

**https://abdulrehman2234.github.io/SkyVault-Unity-3D/**

(Optional CLI equivalent, if you have `gh` installed and authenticated:)

```powershell
gh api -X POST repos/abdulrehman2234/SkyVault-Unity-3D/pages `
  -f "source[branch]=gh-pages" -f "source[path]=/"
```

### Updating the game later

```powershell
powershell -ExecutionPolicy Bypass -File scripts\deploy-web.ps1
```

That rebuilds, refreshes the itch zip and force-adds a new commit to `gh-pages`. The `main` branch (source code) is never modified by the script.

### Notes

- `.nojekyll` is added to the deployment so GitHub Pages serves the Unity files untouched.
- Browser cache can hide a fresh deploy for a minute; use `Ctrl+F5` if you still see an old build.
- Repository size stays small: only the built player lives on `gh-pages`; `Builds/` on `main` is ignored.

---

## 3. itch.io (HTML5 upload)

### A. Create the page (first time only)

1. Sign in at https://itch.io and open **Dashboard > Create new project** (https://itch.io/game/new).
2. Fill in:
   - **Title:** `SkyVault`
   - **Project URL:** e.g. `skyvault` -> `https://<your-username>.itch.io/skyvault`
   - **Classification:** `Games`
   - **Kind of project:** `HTML5` (in the uploads section this is the **"This file will be played in the browser"** option)
   - **Pricing:** `No payments` (free) or your choice
   - **Genre / Tags:** `Platformer`, `3D`, `Unity`, `WebGL`
   - **Description:** copy the overview/controls from `README.md`
   - **Cover image:** 630 x 500 px recommended (optional but makes the page look finished)
3. Under **Uploads**, click **Upload files** and choose:

   ```
   Builds\SkyVault-WebGL-itch.zip
   ```

   Tick **"This file will be played in the browser"** next to the uploaded file and wait until processing finishes.

4. Open **Embed options**:
   - **Viewport:** `1280 x 720` (or "Maximize / fit to page")
   - **Fullscreen button:** enabled
   - **Mobile friendly:** off (the game needs a keyboard and mouse)
   - **Auto-start / click to play:** either is fine; "click to play" guarantees audio and pointer-lock start cleanly after a user click.
5. Set **Visibility & access** to `Public` (use `Unlisted` or `Restricted` while testing).
6. Click **Save & view page**.

Your game is now playable in the browser on its itch.io page. Click inside the game frame once if the page has not focused it, then use WASD / mouse / Space.

### B. Updating with the web UI

Run the deploy script (or `-SkipPages -SkipBuild` to only rebuild the zip from the existing build), upload the new `Builds\SkyVault-WebGL-itch.zip` to the same project, and save.

### C. Alternative: butler CLI

[butler](https://itch.io/docs/butler/) is itch.io's command-line uploader. It pushes the raw `Builds\WebGL` folder directly and handles versioning.

```powershell
# 1. Get butler (download from https://itch.io/docs/butler/ and put it on PATH,
#    or: scoop install butler)
butler --version

# 2. Log in once (opens the browser), or set the ITCH_API_KEY environment variable
#    from https://itch.io/user/settings/api-keys
butler login

# 3. Push the build to the "html5" channel of your game page
butler push Builds\WebGL <your-itch-username>\<game-slug>:html5 --userversion 1.0.0

# 4. Check status
butler status <your-itch-username>\<game-slug>:html5
```

The itch.io page must already exist (step A) before `butler push` can target it.

---

## 4. Troubleshooting

| Symptom | Fix |
| --- | --- |
| `WebGL Build Support is not installed` | Unity Hub > Installs > 6000.3.26f1 > gear icon > Add modules > **WebGL Build Support**. |
| Script says the Unity Editor is open | Save your scenes and close the Editor; batch builds cannot open a project that is already open. |
| GitHub Pages shows 404 | Pages is not enabled yet (see section 2) or the deployment is still propagating. Check the `gh-pages` branch exists on GitHub. |
| Page loads but stays on a blank canvas / decompression error | Confirm the build was made with the provided builder (**Brotli + Decompression Fallback**). Hard-refresh (`Ctrl+F5`). |
| Mouse look does not rotate the camera on web | Click once inside the game canvas so the browser grants pointer lock and keyboard focus. Press `Esc` to pause / release the pointer. |
| No sound | Browsers block audio until the first click; click Play on the main menu (or inside the itch frame) first. Progress/settings are stored per browser (IndexedDB via `PlayerPrefs`). |
| itch.io says the zip is invalid | `index.html` must be at the **root** of the zip - use the generated `Builds\SkyVault-WebGL-itch.zip` rather than zipping the `Builds` folder itself. |
