# EGYPT: BETWEEN WORLDS — Development Roadmap

## Project identity
- Game title: EGYPT: BETWEEN WORLDS
- Fictional coastal city: Marsa Bay
- Genre: single-player open-world urban life simulation / sandbox
- Initial platform: Windows PC
- Engine target: Unity 6 LTS with URP (Unity setup intentionally deferred until the project owner is ready)

## Product vision
Build a connected, explorable fictional Egyptian coastal metropolis. The player should be free to explore, drive, work, own properties and businesses, customise vehicles, and interact with residents without being forced into missions.

The city should feel recognisably Egyptian while remaining fictional. Do not use real Egyptian city names as the fictional city name. Marsa Bay is the city name only; it is not the game title.

## Long-term world target
- One connected city approximately 4.0 × 3.5 km.
- Dense playable urban land, with a substantial coastline, marina/harbour, beaches and waterfront districts.
- Districts: Urban Centre, Coastal City, Luxury Suburbs, Industrial Zone and Historic Quarter.
- The Historic Quarter should represent Egypt's diverse heritage thoughtfully, including Coptic Egyptian heritage, without presenting one identity as universal.
- First-person and third-person camera options.
- Driving, pedestrians, traffic, day/night, weather, economy, jobs, businesses, properties, optional story, and save/load.

## Development principles
1. Build and validate a small vertical slice before expanding the world.
2. Keep the project single-player and Windows-first initially.
3. Profile on the target PC before increasing NPC, traffic, lighting or world complexity.
4. Prefer modular systems and data-driven content.
5. Keep large assets and optional engine modules out of the early project to control storage and download use.
6. Do not claim a feature is complete until it has been implemented and tested in the engine.

## First playable milestone
A small Egyptian mixed-use street connected to a short coastal edge:
- Player movement: walk, run and jump.
- First-person / third-person camera switching.
- One drivable vehicle with enter/exit.
- One enterable building.
- A small number of pedestrians and traffic vehicles.
- Basic time-of-day and a minimal save/load test.
- No mission system required for this milestone.

## Milestone sequence
### M0 — Project foundation
Repository structure, design decisions, coding conventions, and technical constraints.

### M1 — Player foundation
Player movement, camera controller, input handling, and a test environment.

### M2 — Vehicle foundation
One vehicle, driving controls, camera modes, and enter/exit flow.

### M3 — First environment benchmark
One optimised mixed-use street and a coastal section with modular environment pieces.

### M4 — Living-world prototype
A small pedestrian and traffic simulation with basic interactions.

### M5 — Persistence
Save and load the minimum player and world state.

### M6 — Vertical-slice review
Performance, stability, usability, visual quality, and scope review before expansion.

## Current development status
- Repository exists on GitHub.
- Unity installation has not started by the project owner's choice.
- No playable build has been produced yet.
- The next implementation target is the project foundation and then the player-system source files, ready for Unity when the owner authorises engine setup.
