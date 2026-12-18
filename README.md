# SkyVault - 3D Stylized Platformer

A 10-level 3D platformer built with **Unity 6 (URP)** and **C#**, created as a Final Semester Project for *Game Programming Using Unity*.

Sprint, double-jump and slide through floating worlds across three themes - sunny meadows, sunset canyon ruins and frozen night peaks - collecting coins, activating checkpoints and reaching each level's goal portal.

## Play

| Platform | Link |
| --- | --- |
| **Web (GitHub Pages)** | https://abdulrehman2234.github.io/SkyVault-Unity-3D/ |
| **itch.io (HTML5)** | Upload the generated zip to your itch.io page - see [DEPLOYMENT.md](DEPLOYMENT.md) |
| **Windows (standalone)** | Build locally from Unity (File > Build Profiles > Windows) |

## Controls

| Input | Action |
| --- | --- |
| `W` `A` `S` `D` | Move (camera-relative) |
| `Mouse` | Orbit / look with the third-person camera |
| `Space` | Jump - press again in mid-air for a double jump |
| `Left Shift` | Sprint (drains stamina) |
| `Left Ctrl` | Crouch / slide under low barriers |
| `Esc` or `P` | Pause / resume |

## Features

- **10 progressive levels** across three visual themes:
  1. Levels 1-3: Sunny Floating Meadows
  2. Levels 4-6: Sunset Canyon and Ember Ruins
  3. Levels 7-10: Frost Peaks and the Night-Sky Citadel
- **Responsive movement:** camera-relative running, sprint with stamina and FOV kick, crouch and slide (with capsule shrink), coyote time, jump buffering and a double jump.
- **Third-person camera:** smooth orbit/follow, adjustable sensitivity and invert-Y, collision avoidance, sprint FOV kick and impact shake.
- **Obstacles and interactions:** low barriers, spinning sweepers, rotating blades, pendulum hammers, pop-up spikes, moving saws, crumbling platforms, moving platforms, jump pads, checkpoints, coins (including hidden bonus coins) and goal portals.
- **Complete UI:** main menu, level select (locks, best time, coin/star rating), controls guide, options, HUD (level name, hearts/lives, stamina, coins, score, timer), pause menu and victory / game-over screen.
- **Persistent options** via `PlayerPrefs`: master/music/SFX volume, camera sensitivity, invert Y, quality preset (Low/Medium/High), resolution, fullscreen and VSync.
- **Presentation:** gradient skybox with clouds, soft-shadow sun, distant mountains/islands/ruins/waterfalls, bloom, ACES tonemapping, vignette, ambient particles (dust, leaves, snow, embers, stars), VFX for footsteps, landings, coins, hits and deaths, and a complete music + SFX set through `AudioManager`.

## Tech Stack

- **Engine:** Unity `6000.3.26f1`, Universal Render Pipeline `17.3`
- **Language:** C#
- **Input:** Unity Input System `1.20` (`Keyboard.current` / `Mouse.current`)
- **UI:** uGUI built at runtime from modular scripts (`Assets/Scripts/UI`)
- **Animation:** legacy `Animation` component with custom clips (Idle, Walk, Run, Jump, Crouch, Slide, Death)
- **Scenes:** `MainMenu`, `Level01`-`Level10`, `GameOverWin` (all registered in Build Settings, MainMenu first)
- **Content pipeline:** deterministic editor builders in `Assets/Editor/PlatformerBuildTools` generate levels, prefabs, materials and menus

## Run in the Unity Editor

1. Install **Unity 6000.3.26f1** with the **WebGL Build Support** module (needed for the web build).
2. Open the `SkyVault` folder with Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

The Windows standalone build target is already installed on the original development machine; add **Windows Build Support** in Unity Hub if it is missing elsewhere.

## Build for the Web

The project ships a one-click WebGL builder (`Assets/Editor/PlatformerBuildTools/WebGLBuilder.cs`).

- **In Unity:** run `SkyVault > Build WebGL` from the menu bar.
- **From the command line (Editor closed):**

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Unity.exe" -batchmode -quit `
  -projectPath . -buildTarget WebGL `
  -executeMethod StylizedPlatformer.EditorTools.WebGLBuilder.BuildWebGLBatch `
  -logFile Builds\webgl-build.log
```

The builder writes to `Builds/WebGL` (ignored by git) and configures:

- Product/company name `SkyVault`, 1280x720 default canvas
- **Brotli compression + Decompression Fallback**, so the game runs on static hosts that cannot send custom `Content-Encoding` headers (GitHub Pages, itch.io)
- WebGL threads disabled (no COOP/COEP headers required)
- The custom `SkyVault` WebGL template (SkyVault logo, loading bar and fullscreen button) when `Assets/WebGLTemplates/SkyVault` exists, otherwise Unity's default template

## Deploy

One script builds the WebGL player, creates the itch.io zip and publishes to GitHub Pages:

```powershell
# Close the Unity Editor first (batch build needs the project lock)
powershell -ExecutionPolicy Bypass -File scripts\deploy-web.ps1
```

What it does:

1. Runs the WebGL batch build into `Builds/WebGL`.
2. Creates `Builds/SkyVault-WebGL-itch.zip` with `index.html` at the zip root.
3. Force-pushes a fresh build commit to the `gh-pages` branch of `origin` (your `main` branch and working tree are untouched) with a `.nojekyll` file.

Useful switches: `-SkipBuild` (republish an existing build), `-SkipPages`, `-SkipItchZip`, `-Message "..."`, `-UnityPath "..."`.

See **[DEPLOYMENT.md](DEPLOYMENT.md)** for the GitHub Pages setup and the exact itch.io upload steps (web UI and optional `butler` CLI).

## Project Structure

```
Assets/
  Animations/            Legacy clips (Idle, Walk, Run, Jump, Crouch, Death)
  Editor/PlatformerBuildTools/
    LevelBuilder.cs      Procedural level/menu scene builders + themes
    GameSetupBuilder.cs  Project setup, materials, prefabs, animation setup
    BuilderUtil.cs       Shared model/material/collider/prefab helpers
    WebGLBuilder.cs      Web player settings + WebGL build entry points
  Prefabs/               Player, obstacles, coins, checkpoints, goal portal
  Resources/             Runtime UI sprites + AudioManager prefab
  Scenes/                MainMenu, Level01-10, GameOverWin
  Scripts/
    Core/                GameManager, SettingsManager, AudioManager, Bootstrap
    Player/              PlayerController, ThirdPersonCamera
    Gameplay/            Coins, checkpoints, hazards, platforms, jump pads, goal
    Effects/             VFX and ambient particles
    UI/                  RuntimeUI, UIManager, MainMenuUI, OptionsUI, GameOverUI
    Level/               Scene bootstrap / level metadata
scripts/
  deploy-web.ps1         Build WebGL + itch zip + gh-pages publisher
DEPLOYMENT.md            GitHub Pages and itch.io deployment guide
ASSET_CREDITS.txt        Third-party asset list and licenses
```

## Credits

All third-party art, UI and audio assets are **CC0 1.0 (public domain)** from [Kenney](https://kenney.nl/assets): Platformer Kit, Nature Kit, Animated Characters Protagonists, UI Pack and Game Icons. Original music, SFX and procedural visuals were created for this project.

See [ASSET_CREDITS.txt](ASSET_CREDITS.txt) for the full list.

## Repository

https://github.com/abdulrehman2234/SkyVault-Unity-3D
