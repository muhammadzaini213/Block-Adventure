<div align="left">

# Block Adventure

**A 9×9 block puzzle for Android — drag, drop, clear lines, and chase the bonus color.**

![Unity](https://img.shields.io/badge/Unity_2022.3-fed001?style=for-the-badge&logo=unity&logoColor=1a1a00)
![C#](https://img.shields.io/badge/C%23-2d2d2d?style=for-the-badge&logo=dotnet&logoColor=fed001)
![Android](https://img.shields.io/badge/Android-fed001?style=for-the-badge&logo=android&logoColor=1a1a00)
![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-2d2d2d?style=for-the-badge&logo=githubactions&logoColor=fed001)

</div>

## Preview

<p align="center">
  <img src="docs/preview-game.png" width="48%" alt="Placing blocks on the 9×9 grid">
  <img src="docs/preview-best-score.png" width="48%" alt="New best score popup">
</p>

> Built as a Unity skill test submission.

## Features

- **Three ways to clear:** complete a full row, a full column, or a 3×3 area — clearing several at once raises the multiplier.
- **Bonus color:** each clear rolls a new color, and every placed block of that color is cleared for extra points.
- **Placement preview:** squares turn green where a shape fits and red where it does not.
- **Best score:** the highest score is saved on the device and shown with its own popup.
- **Separate audio switches:** music and sound effects turn off independently, and both settings are remembered.

## Installation

Download an APK from [Releases](https://github.com/muhammadzaini213/Block-Adventure/releases), or build one from source with Unity 2022.3.62f3.

```bash
# 1. Get the project
git clone https://github.com/muhammadzaini213/Block-Adventure.git

# 2. Open the folder in Unity Hub with the Android module installed

# 3. Build an APK from the menu: Build > Android > ARM64 APK
#    The file is written to Builds/
```

| APK | Architecture | Devices |
|---|---|---|
| `BlockAdventure-arm64.apk` | arm64-v8a | Most current phones |
| `BlockAdventure-armv7.apk` | armeabi-v7a | Older 32-bit phones |

## Usage

| Action | Input |
|---|---|
| Place a block | Drag it from the panel and drop it on the grid |
| Toggle music or sound effects | Tap the switch at the top |
| Return to the menu | Tap the back arrow |

> The game ends when none of the three shapes in the panel fits on the grid.

## Automated builds

`.github/workflows/android.yml` builds both APKs on GitHub Actions.

| Trigger | Result |
|---|---|
| Push to `main`, pull request, manual run | Both APKs as run artifacts |
| Push the tag that matches `VERSION` | Both APKs in a GitHub release |

| Secret | Content |
|---|---|
| `UNITY_EMAIL` | Unity account email |
| `UNITY_PASSWORD` | Unity account password |

> Add both secrets under Settings > Secrets and variables > Actions before the first run.

## Versioning

`VERSION` holds the version as `MAJOR.MINOR.PATCH+BUILD_COUNT`. The script copies it into the Unity project settings.

```bash
python3 scripts/version.py bump patch  # 1. Bug fix: patch, new feature: minor, breaking change: major
python3 scripts/version.py check       # 2. Confirm the Unity settings match VERSION
python3 scripts/version.py tag         # 3. Print the tag to use for the release
```

> The build count never resets — Android uses it as the version code. A release tag must match `VERSION`, or the build stops.

## Project structure

```
Block-Adventure/
├── .github/workflows/       # Android build for armv7 and arm64
├── Assets/
│   ├── Editor/
│   │   ├── Build/           # APK build script and menu
│   │   └── Shape/           # Inspector for drawing shapes
│   └── _Game/
│       ├── Prefabs/         # Grid square, shapes, popups
│       ├── Scenes/          # MainMenu and GameScene
│       ├── ScriptableObjects/  # Shapes, bonus colors, score config
│       └── Scripts/
│           ├── Audio/       # Music and sound effect players
│           ├── Core/        # Grid, shapes, bonus, scoring, game over
│           └── UI/          # Menus, score display, popups
├── docs/                    # README images
├── scripts/version.py       # Version tool
└── VERSION                  # Current version
```

> Lighting bake (Tes 2) is not included — Unity's baking pipeline had a compatibility issue on Linux.

## License

No license file is included. The game art comes from the asset pack supplied with the skill test and belongs to its owner.

## Connect

[![Portfolio](https://img.shields.io/badge/Portfolio-fed001?style=for-the-badge&logo=google-chrome&logoColor=1a1a00)](https://zaini.web.id/)
[![Itch.io](https://img.shields.io/badge/ITCH.IO-2d2d2d?style=for-the-badge&logo=itch.io&logoColor=fed001)](https://lordzaini.itch.io/)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-fed001?style=for-the-badge&logoColor=1a1a00)](https://www.linkedin.com/in/muhammad-zaini-a8582b306)
