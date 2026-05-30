# Technical and Gameplay Implementation Summary

## Scope

This sheet summarizes the solutions adopted for the Unity test assignment.

## Gameplay Solutions

### Character acceleration, braking, and inertia

- Horizontal movement was reduced to a focused one-axis controller and smoothed with `Mathf.Lerp`.
- Acceleration uses the configurable `_speedMultiplier`.
- Braking uses a stronger smoothing value when input is released: `_speedMultiplier * 3f`. This keeps movement responsive while shortening the inertia slide.
- Walk, idle, and run thresholds are configurable and drive the gait state used by animation.
- Grounded state and ceiling collisions are read from `CharacterController.Move` collision flags, avoiding a separate ground-check query.

Implementation: `Assets/Scripts/Gameplay/Player/CharacterMovementController.cs`  

### Responsive jump and air jump

- Ground jump logic was centralized in `TryJump()` and `Jump()`.
- A configurable `_maxAirJumps` value adds an air jump and is reset after landing or respawn.
- The movement controller raises `AirJumpPerformed` only when the additional air jump is used.
- `AirJumpBackpackController` subscribes to that event and presents a short DOTween squash-and-return animation.
- Backpack axes are animated separately to create a stronger bounce. The flame uses `DOPunchScale`, which produces an elastic burst and returns to its initial scale automatically.
- Active tweens are killed and scales are restored before replay or disable, preventing accumulated scale errors.

Implementation: `Assets/Scripts/Gameplay/Player/CharacterMovementController.cs`, `Assets/Scripts/Gameplay/Player/AirJumpBackpackController.cs`, `Assets/Prefabs/Player.prefab`  

### Weighted ceiling impact

- Upward collisions are detected through `CollisionFlags.Above`.
- Impact strength is calculated relative to the character's upward speed.
- A stronger impact applies a downward recoil, horizontal damping, and a short period of reduced air control.
- Impact weight fades over time and is exposed to animation state.
- `CeilingHitImpactPerformed` decouples physics from visual response.
- The animation controller stops the jump animation, triggers the ceiling-impact state when available, and blends head look, body look, and lean values to emphasize the hit.
- Animator parameter hashes are cached and optional parameters are checked before use.

Implementation: `Assets/Scripts/Gameplay/Player/CharacterMovementController.cs`, `Assets/Scripts/Gameplay/Player/CharacterAnimationController.cs`, `Assets/Scripts/Gameplay/Player/SimpleCharacterController.cs`  

### Special bonus block headbutt

- The character checks upward collider hits and filters them by vertical speed and underside-facing hit normal.
- A `BonusCubeComponent` is resolved from the hit collider or its parent.
- Valid hits spawn a configurable `+1` popup through the existing Damage Numbers Pro plugin.
- A short cooldown prevents duplicate popup spawning from a single impact.
- The popup prefab is preloaded during initialization to avoid a first-use hitch.
- The block runs a DOTween sequence with squash, upward movement, rebound, and return-to-origin animation.

Implementation: `Assets/Scripts/Gameplay/Level/BonusCubeComponent.cs`, `Assets/Prefabs/BonusCube Variant.prefab`, `Assets/Prefabs/PopupText.prefab`  

### Camera improvements

- Cinemachine follow framing was adjusted for the platforming view.
- Follow damping was reduced on the vertical and depth axes for a more responsive camera.
- `CinemachineHardLookAt` was added with an elevated look-at offset to keep the character and upcoming platforms readable.

Implementation: `Assets/Scenes/Game.unity`  

## Technical Solutions

### Player architecture

The original monolithic controller was split into smaller responsibilities:

- `SimpleCharacterController`: frame orchestration and event wiring.
- `CharacterMovementController`: movement, jump, gravity, collision response, and respawn state.
- `CharacterAnimationController`: animator parameter updates and impact feedback.
- `CharacterAnimationState`: a data structure passed from movement to animation.
- `AirJumpBackpackController`: isolated air-jump visual feedback.

Events are used for air-jump and ceiling-impact feedback so presentation code does not drive physics behavior.

### Prefabs, scene hierarchy, and folders

- The player was extracted into `Assets/Prefabs/Player.prefab`.
- Reusable gameplay objects were organized under `Assets/Prefabs`.
- Gameplay scripts were grouped under `Assets/Scripts/Gameplay/Player` and `Assets/Scripts/Gameplay/Level`.
- Imported content and plugins were moved under `Assets/ThirdParty`.
- Project-owned settings were separated under `Assets/Settings`.
- The scene hierarchy was reorganized into named groups including `Scene`, `Environment`, `Hazards`, `Collectibles`, and `DynamicPlatforms`.

### Additional low-cost polish

- Damage Numbers Pro popup naming and presentation were cleaned up.
- TextMesh Pro assets were updated for the current Unity version.
- Player animation transitions were tuned, followed by an idle head-bump correction.
- Falling-platform Rigidbody reset logic was updated to use the current velocity API.
- Backpack and flame values were moved into the reusable player prefab to avoid scene-only overrides.
