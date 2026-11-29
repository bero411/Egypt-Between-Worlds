# EGYPT: BETWEEN WORLDS — Unity Source

This folder contains the game's Unity-side source files. The Unity project itself is intentionally not generated or tested until the project owner is ready to install Unity.

## Current source milestone

### Player movement
- `Scripts/Player/PlayerController.cs`
- Walk with WASD
- Run while holding Left Shift
- Jump with Space
- Uses a Unity CharacterController

### Mouse look
- `Scripts/Camera/PlayerLook.cs`
- Mouse controls player yaw and camera-pivot pitch
- Escape unlocks the cursor; left-click locks it again

### Camera switching
- `Scripts/Camera/CameraModeSwitcher.cs`
- Press V to switch between first-person and third-person camera rigs

## Required scene setup (when Unity is installed)

1. Create a Unity 6 LTS 3D URP project.
2. Create a Player root GameObject and add a CharacterController.
3. Add PlayerController and PlayerLook to the Player root.
4. Create a child transform for the camera pivot and assign it to PlayerLook.
5. Create two separate camera rig GameObjects and assign them to CameraModeSwitcher.
6. Place the first-person camera at eye height under the player pivot.
7. Place the third-person camera behind the player. A follow/obstruction controller will be added in a later implementation pass.
8. Ensure the project uses the legacy Input Manager or the "Both" Active Input Handling setting. These initial scripts use UnityEngine.Input.

## Known limitations

- These scripts are source code only; they have not been compiled or tested in Unity yet.
- The third-person camera currently needs a manually positioned rig. Smooth follow, camera collision and shoulder controls are future work.
- Animation, interaction, vehicle entry/exit, saving, NPCs, traffic and world streaming are not implemented yet.
- The player controller is a foundation, not a finished character system.

## Performance approach

Keep the first test scene small. Profile on the baseline PC before increasing world complexity.
