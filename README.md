# SkyVault — 3D Stylized Platformer

## Overview
**SkyVault** is a 3D stylized platformer developed in **Unity** using **C#** as a Final Semester Project for *Game Programming Using Unity*. Players navigate across 10 progressively challenging floating obstacle courses using responsive movement mechanics—including sprinting, jumping, and crouching/sliding—while collecting coins, activating checkpoints, and overcoming dynamic physics-based hurdles to reach each level's goal portal.

---

## Key Features
- **10 Progressive Levels:** Escalating difficulty across themed environments (Floating Meadows, Sunset Ruins, and Sky Peaks) with unlockable level progression.
- **Responsive Third-Person Controls & Camera:** Smooth camera-relative movement, sprint with stamina management, crouch/slide for low barriers, coyote time, and a collision-aware third-person orbit/follow camera.
- **Dynamic Hurdles & Interactive Objects:**
  - Collectible animated coins & scoring system
  - Moving platforms & physics-driven jump pads
  - Spinning sweeper bars, swinging pendulums, pop-up spike traps, and crumbling platforms
  - Low overhead barriers requiring crouch/slide mechanics
  - Mid-level checkpoints and a 3-lives respawn system
- **Complete UI & Settings System:** Main Menu, 10-stage Level Select with best scores/times, Pause Menu, Victory/Game Over screens, and persistent `PlayerPrefs` settings (Audio sliders, Camera Sensitivity, Invert Y, Graphics Quality, and Fullscreen).
- **Audio & Visual Polish:** Stylized lighting, distant environmental scenery, particle VFX, background music, and gameplay sound effects.

---

## Controls
| Key / Input | Action |
| :--- | :--- |
| `W / A / S / D` | Move |
| `Mouse` | Orbit Camera |
| `Space` | Jump |
| `Left Shift` | Sprint |
| `Left Ctrl` | Crouch / Slide |
| `Esc` / `P` | Pause / Resume |

---

## Technologies Used
- **Game Engine:** Unity (`[Insert Your Unity Version, e.g., Unity 2022.3 LTS / Unity 6]`)
- **Programming Language:** C#
- **Core Unity Systems:** Rigidbody Physics, Colliders & Triggers, Animator Controller, UI Canvas / TextMeshPro, AudioManager, Scene Management, and `PlayerPrefs`..
- **Version Control:** Git & GitHub

---

## Execution Instructions

### Option 1: Play the Windows Build (Standalone)
1. Download or locate the `Builds/Windows/` folder (or the latest release ZIP).
2. Extract all files into a single folder.
3. Double-click **`SkyVault.exe`** to launch the game.

### Option 2: Run in Unity Editor
1. Clone this repository:
   ```bash
   git clone [https://github.com/YOUR_USERNAME/YOUR_REPO.git](https://github.com/YOUR_USERNAME/YOUR_REPO.git)..   
