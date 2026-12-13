# GoalieBot Soccer

![Unity](https://img.shields.io/badge/Unity-6000.1-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Gameplay%20scripts-512BD4?logo=csharp&logoColor=white)
![URP](https://img.shields.io/badge/Render%20Pipeline-URP-222222)

A compact, physics-driven 3D robot soccer game made in Unity. You drive a two-wheeled robot around the pitch, line the ball up against your bumper, and try to beat an AI goalkeeper. The keeper predicts where each shot will cross the goal line and moves to intercept it.

<p align="center">
  <img src="docs/goalie-ai.svg" alt="How the goalie AI predicts and intercepts shots" width="100%">
</p>

## Features

- **Predictive goalie AI.** The keeper estimates the ball's time to the goal line, projects the crossing point, and leads the shot. When there is no threat it relaxes back toward the centre. Its target is clamped to the goal mouth and smoothed so it never jitters.
- **Fair, physics-based movement.** The goalie drives under the same top-speed and acceleration limits as the player, through the same velocity-based controller. Neither robot can teleport or strafe.
- **Tank-style handling.** Lateral friction removes sideways sliding, so turns are tight and lines are clean.
- **Responsive kicking.** Kicks fire only when the ball is in the kick zone and in front of the robot. A short input buffer and a cooldown make timing feel crisp.
- **Animated wheels.** Rim speed comes from differential-drive kinematics (`v ± ω·halfTrack`), so the wheels counter-rotate when you turn on the spot.
- **Match flow.** Goal triggers update the HUD (goals and conceded), play a sound cue and reset the ball to the centre spot. A short debounce prevents double counting.
- **Smooth third-person camera** that follows the robot's heading.
- **Tuned physics materials** for the ball, ground and walls, giving a ball that rolls, slows and bounces believably.

## Controls

| Action | Keys |
| --- | --- |
| Drive forward / backward | `W` / `S` or `↑` / `↓` |
| Turn left / right | `A` / `D` or `←` / `→` |
| Kick | `Space` or left mouse button |

## Getting Started

### Requirements

- **Unity 6000.1.12f1** (Unity 6) with the Universal Render Pipeline. Other Unity 6 versions should also work.

### Setup

1. Clone the repository and open the folder in Unity Hub.
2. Add the two free Asset Store packages listed under [Third-party assets](#third-party-assets) to your Unity account. Then import them through **Window → Package Manager → My Assets**.
   - Import them before opening the scene. Their asset GUIDs match the references in the scene, so the ball and wheel rims link up automatically.
3. Open `Assets/Scenes/Main.unity` and press **Play**.

> [!NOTE]
> The Asset Store packages are not included in this repository, because their license does not allow redistributing source assets. Without them the ball and wheel rims appear as missing references.

## How It Works

| Script | Responsibility |
| --- | --- |
| [`RobotController`](Assets/Scripts/RobotController.cs) | Player input, velocity-based driving with lateral friction, buffered kick with cooldown |
| [`GoalieAI`](Assets/Scripts/GoalieAI.cs) | Shot prediction, interception targeting, patrol limits, anti-stuck behaviour |
| [`KickZoneKicker`](Assets/Scripts/KickZoneKicker.cs) | Trigger-based kick that applies an impulse along the robot's heading |
| [`WheelAnimator`](Assets/Scripts/WheelAnimator.cs) | Wheel spin from forward speed and yaw rate (differential drive) |
| [`GameManager`](Assets/Scripts/GameManager.cs) | Score state, ball reset, event-driven score updates |
| [`GoalTrigger`](Assets/Scripts/GoalTrigger.cs) | Goal detection and audio feedback |
| [`ScoreUI`](Assets/Scripts/ScoreUI.cs) | HUD bound to the `OnScoreChanged` event (TextMeshPro) |
| [`CameraFollow`](Assets/Scripts/CameraFollow.cs) | Smoothed third-person follow camera |

All movement runs in `FixedUpdate` on rigidbodies. Input is read in `Update` and buffered, so kicks are never dropped between physics steps.

## Project Structure

```
Assets/
├── Scenes/Main.unity          # The match
├── Scripts/                   # Gameplay code (C#)
├── Prefabs/                   # Player robot
├── Materials/, PhysicsMaterials/
├── UI/                        # Sound effects
├── Settings/                  # URP assets
└── TextMesh Pro/              # TMP essential resources
docs/goalie-ai.svg             # AI diagram
```

## Third-party Assets

These free packages from the Unity Asset Store are used under the standard [Unity Asset Store EULA](https://unity.com/legal/as-terms). Import them before playing.

| Asset | Author | Used for |
| --- | --- | --- |
| [Low Polygon Soccer Ball](https://assetstore.unity.com/packages/3d/low-polygon-soccer-ball-84382) | Ahmet Gencoglu | Match ball |
| [Rims](https://assetstore.unity.com/packages/3d/vehicles/land/rims-123792) | MARCIN'S ASSETS | Robot wheel rims |
