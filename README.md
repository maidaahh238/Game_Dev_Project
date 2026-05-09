# Sky Road Racer

A 3D arcade stunt-driving game built in Unity where you navigate a cartoon car through floating road tracks in the sky, dodge obstacles, conquer ramps, and race against the clock.

## Game Features

- **Arcade Car Physics** — Responsive, fun driving with acceleration, braking, and drift-style steering
- **Floating Sky Tracks** — Roads, ramps, and platforms suspended in the sky
- **Multiple Levels**:
  - Level 1: Daytime — Road track with wooden ramps, crate obstacles, grass platforms
  - Level 2: Daytime — Zigzag sky roads with castle structures and tight turns
  - Level 3: Night — Urban floating roads with buildings and barriers
- **Timer System** — Race against the clock with best-time tracking per level
- **Checkpoint System** — Respawn at the last checkpoint when falling off
- **Destructible Obstacles** — Wooden crates can be pushed or smashed
- **Dynamic Camera** — Third-person chase camera with speed-based FOV
- **Cloud Ambience** — Procedurally spawned drifting clouds

## Project Structure

```
Assets/
├── Scripts/
│   ├── CarController.cs        — Main car physics and input
│   ├── CameraFollow.cs         — Third-person chase camera
│   ├── GameManager.cs          — Game state, timer, level flow
│   ├── UIManager.cs            — HUD, menus, overlays
│   ├── Checkpoint.cs           — Checkpoint and finish triggers
│   ├── Obstacle.cs             — Pushable/destructible obstacles
│   ├── TrackBuilder.cs         — Procedural track generation
│   ├── RoadMeshGenerator.cs    — Runtime road mesh creation
│   ├── CloudSpawner.cs         — Ambient cloud system
│   ├── SkyController.cs        — Sky/lighting themes per level
│   ├── AudioManager.cs         — Engine sound, SFX, music
│   ├── MainMenu.cs             — Main menu with level select
│   ├── LevelSetup.cs           — Per-scene configuration
│   ├── WheelVisual.cs          — Wheel spin/steer visuals
│   └── FloatingObject.cs       — Rotation/float utility
├── Editor/
│   └── SkyRoadTools.cs         — Custom editor tools for building levels
├── Scenes/
├── Prefabs/
└── Materials/
```

## Setup Instructions

1. Open in Unity 2022.3 LTS or later (Built-In Render Pipeline)
2. Create scenes: `MainMenu`, `Level1`, `Level2`, `Level3`
3. Use **Tools > Sky Road Racer > Setup Scene** to initialize each level
4. Use the editor tools to place road segments, ramps, obstacles
5. Set the "Player" tag on the car object
6. Add scenes to Build Settings in order
7. Create a "Ground" layer and assign it to all road/ramp objects
8. Configure the CarController's groundLayer to include the Ground layer

## Controls

| Key | Action |
|-----|--------|
| W / Up Arrow | Accelerate |
| S / Down Arrow | Brake / Reverse |
| A/D or Left/Right | Steer |
| R | Restart Level |
| Escape | Pause Menu |

## Requirements

- Unity 2022.3 LTS or newer
- TextMeshPro package (included by default)
- Built-In Render Pipeline

## Building Levels

Use the custom editor tools under **Tools > Sky Road Racer**:
- **Create Road Segment** — Flat road piece (8m wide)
- **Create Ramp** — Angled wooden ramp
- **Create Crate Obstacle** — Pushable wooden crate with physics
- **Create Barrier** — Static red/white barrier
- **Create Checkpoint** — Trigger zone with spawn point
- **Create Warning Sign** — Decorative danger sign
- **Create Player Car** — Placeholder car with components
- **Create Cloud** — Cloud puff decoration
- **Setup Scene** — Add all required managers

Position and rotate pieces manually in the Scene view to design your floating track layouts. Connect road pieces edge-to-edge to create continuous paths.

## License

This project is provided as-is for personal/educational use.
