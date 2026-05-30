# Platformer

A Unity platformer test assignment focused on responsive character controls and gameplay polish. The project uses Unity `6000.4.3f1` and the Universal Render Pipeline.

## Highlights

- Smoothed one-axis movement with configurable acceleration, braking, inertia, and animation thresholds.
- Ground and air jumps with a backpack squash-and-burst effect for the additional jump.
- Weighted ceiling impacts with recoil, reduced air control, and animation feedback.
- Headbutt-triggered bonus blocks with a `+1` popup and a squash-and-rebound animation.
- Tuned Cinemachine framing and damping for a clearer platforming view.

## Structure

The player controller is split into focused components for movement, animation, orchestration, and air-jump visuals. Reusable gameplay objects live under `Assets/Prefabs`, gameplay scripts under `Assets/Scripts/Gameplay`, project-owned settings under `Assets/Settings`, and imported packages under `Assets/ThirdParty`.

Open `Assets/Scenes/Game.unity` to run the main scene.

For a detailed breakdown, see [IMPLEMENTATION_SUMMARY.md](IMPLEMENTATION_SUMMARY.md).
