# First Playable Slice — Assembly Guide

This guide describes how to assemble the first Unity test scene after the project owner is ready to install Unity. The repository currently contains source code, not a built scene or executable.

## Target

A small test block in the fictional coastal city of Marsa Bay. The first scene is a systems test, not yet the full city:
- A controllable player
- First-person and third-person camera roots
- One drivable vehicle
- Enter/exit interaction
- A working day/night clock
- One save slot

## Project settings

- Unity 6 LTS
- 3D URP template
- Active Input Handling: Input Manager (Old) or Both
- Create a ground plane with a collider and a few simple test buildings
- Keep the test scene small while profiling

The current scripts use UnityEngine.Input and the default axes/buttons:
- Horizontal / Vertical
- Mouse X / Mouse Y
- Jump

## Player hierarchy

Create this hierarchy:

```text
Player
├── CameraPivot
│   ├── FirstPersonCameraRoot
│   │   └── FirstPersonCamera
│   └── ThirdPersonCameraRoot
│       └── ThirdPersonCamera
└── (CharacterController, PlayerController, PlayerLook,
    PlayerInteractor, CameraModeSwitcher)
```

Recommended initial CharacterController values:
- Height: 1.8
- Radius: 0.35
- Center: (0, 0.9, 0)

Assign the CameraPivot to PlayerLook. Assign the active camera to PlayerInteractor. Put both camera roots under the player, then assign them to CameraModeSwitcher. The camera roots should be positioned separately: first-person at eye height, third-person several metres behind and slightly above the player.

## Vehicle hierarchy

Create a vehicle root with:
- Rigidbody (not kinematic)
- Collider(s) sized to the vehicle body
- ArcadeVehicleController
- VehicleSeat
- A child DriverSeat transform
- A child ExitPoint transform beside the vehicle
- A child VehicleCameraRoot containing a camera
- A child GroundCheck close to the underside

Assign all references in VehicleSeat and ArcadeVehicleController. The vehicle's collider must not block the player interaction ray from reaching the VehicleSeat component; place the seat component on the collider's object or a parent.

Initial Rigidbody guidance:
- Mass: around 1,200
- Interpolate: enabled (the script also sets this)
- Collision Detection: Continuous
- Freeze rotation X and Z only if the vehicle tips too easily; avoid freezing Y

The arcade controller is intentionally simple. It is a first driving prototype, not final vehicle simulation.

## World and saving

Create an empty object named WorldSystems:
- Add WorldClock and assign a directional Light as Sun
- Add SaveGameManager and assign Player and WorldClock

Controls:
- WASD: walk / drive
- Left Shift: run
- Space: jump on foot / brake in vehicle
- Mouse: look
- V: first-/third-person mode
- E: interact / enter vehicle
- Escape: unlock mouse
- F5: save
- F9: load

## Important implementation notes

- Vehicle entry disables the on-foot movement and look scripts, hides the player camera root, and enables the vehicle camera.
- Vehicle exit requires an assigned ExitPoint.
- Save data currently covers player position/yaw and world time only. It does not yet save vehicles, money, inventory, properties, mission state or NPC state.
- Add a simple HUD in a later pass to display the interaction prompt, speed and clock.
- Do not treat a successful script upload as proof of a working Unity build. Compile and test the assembled scene before calling this milestone playable.
