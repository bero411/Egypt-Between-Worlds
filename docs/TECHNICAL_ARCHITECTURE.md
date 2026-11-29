# EGYPT: BETWEEN WORLDS — Technical Architecture

## Architecture goals
- Modular, testable systems with clear ownership.
- Keep gameplay code independent from specific art assets wherever practical.
- Prefer simple systems that can be profiled on the project's baseline PC.
- Avoid premature large-world, crowd, traffic, multiplayer, or online-service complexity.

## Planned runtime systems

### Core
- Game bootstrap and scene flow
- Central configuration and quality settings
- Input actions and rebinding
- Save-game service and versioned save data
- Lightweight event/messaging conventions

### Player
- Player movement and grounded state
- First-person and third-person camera modes
- Interaction detection and interaction interface
- Animation integration layer (added when character assets are selected)

### Vehicles
- Vehicle controller abstraction
- Enter/exit interaction
- Driving camera and on-foot camera handoff
- Vehicle data configuration

### World
- District and location data
- Modular environment prefabs
- Time-of-day controller
- Weather controller (later milestone)
- Scene/area loading strategy, selected only after profiling

### Living world
- Pedestrian behaviour states
- Traffic vehicle behaviour
- Basic interaction and schedule hooks
- Simulation distance / update throttling

### Persistence
- Versioned save schema
- Player transform and selected state
- Owned vehicle/property state when those systems exist
- Safe handling of missing or outdated save data

## Initial repository layout

The Unity project is intentionally not created until the owner is ready to install Unity.

```text
Egypt-Between-Worlds/
├── README.md
├── LICENSE
└── docs/
    ├── DEVELOPMENT_ROADMAP.md
    └── TECHNICAL_ARCHITECTURE.md
```

When the Unity project is authorised, its planned source layout will be:

```text
Assets/
└── _Project/
    ├── Art/
    ├── Audio/
    ├── Materials/
    ├── Prefabs/
    ├── Scenes/
    ├── Scripts/
    │   ├── Core/
    │   ├── Player/
    │   ├── Camera/
    │   ├── Interaction/
    │   ├── Vehicles/
    │   ├── World/
    │   ├── AI/
    │   └── Save/
    ├── Settings/
    └── UI/
```

## Engineering constraints
- Baseline hardware: Ryzen 5 4600G, GTX 1650 4 GB, 16 GB RAM.
- Initial performance test target: 1280×720 on Low/Medium settings.
- Treat stable 30 FPS as the initial minimum gate; 60 FPS is an optimisation goal, not a guarantee.
- Keep real-time shadow-casting lights limited.
- Use LODs, texture compression, occlusion and baked/mixed lighting where appropriate.
- Measure CPU, GPU, memory and frame-time behaviour before increasing simulation counts.

## Current implementation status
This document describes intended architecture, not completed runtime systems. No Unity scripts have been engine-tested yet. The first code milestone is the player controller and camera switching.
