# Block Adventure

A puzzle game where you arrange blocks on a grid to score points. Built with Unity as part of a skill test submission.

---

## 🎮 How to Play

- **Drag** blocks from the block slot panel
- **Drop** them onto the 9×9 grid
- Score points by completing a **full vertical line** or a **3×3 area** on the mother grid
- Use the **bonus system** to clear same-colored blocks and rack up extra points
- Beat your **high score**!

### Controls
| Action | Input |
|---|---|
| Place block | Drag & Drop (touch / mouse) |
| Toggle audio | Button on UI |

---

## ✨ Features

### Core Gameplay
- 9×9 mother grid with line and area clear mechanics
- Block slot system with drag-and-drop placement
- Scoring system with high score tracking

### Bonus System
- Gacha-style bonus mechanic
- Clears same-colored blocks from the grid
- Awards bonus points on activation

### Game Feel & Polish
- Grid flash feedback when points are scored
- Background music with on/off toggle
- SFX with on/off toggle
- Audio managed via reusable Singleton AudioManager

### Architecture
- Clean, modular codebase, not a direct tutorial copy
- Singleton pattern for audio management
- Designed for maintainability and extensibility

---

## 📦 Build

| Platform | File |
|---|---|
| Android | `BlockAdventure.apk` |

---

## 🛠 Tech Stack

- Unity (2D)
- C#
- Audio: OGG (music) / WAV (SFX)

---

## 📝 Notes

- Lighting bake (Tes 2) skipped due to Linux platform compatibility issue with Unity's baking pipeline
- All core and additional features from Tes 1 are fully implemented and tested on Android

---

*Submitted by: [Muhammad Zaini]*
