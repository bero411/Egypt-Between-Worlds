# THE ATLAS OF ABSENCE
## Game Design Document (GDD)
**Document status:** Draft 0.1 — foundational design  
**Project type:** Original premium PC horror game  
**Working title:** The Atlas of Absence (not final)  
**Primary platform:** Windows PC / Steam target  
**Modes:** Single-player campaign + purpose-built online co-op missions  
**Engine recommendation:** Unity 6 LTS, Universal Render Pipeline (URP)  
**Audience:** Players who enjoy atmospheric psychological horror, exploration, environmental puzzles and cooperative problem-solving  
**Design rule:** The game must be frightening and memorable because of its ideas and systems, not because it relies on constant jump scares.

---

# 1. Executive summary

The Atlas of Absence is a first-person psychological mystery-horror game set in a fictional modern Egyptian coastal town. The town's official maps, building plans and public records do not agree with the physical place. Rooms appear where no room should exist; corridors connect to locations that were removed from the town's records; and two people standing in the same place can perceive different versions of its layout.

The player is not simply exploring a haunted building. The player is investigating a place whose geography behaves like a damaged record of human memory.

The defining mechanic is **the Survey**: players use a handheld mapping device to compare the physical environment with an alternate recorded layout. In single-player, the player deliberately switches between two spatial layers and uses clues from each to navigate. In co-op, different players can receive different versions of the same space and must communicate, mark routes and coordinate actions to make progress.

The game has two connected experiences:

1. **Single-player campaign:** A complete authored story with a protagonist, supporting cast, mysteries, escalating threats and a conclusive ending.
2. **Co-op Expeditions:** A separate set of replayable, teamwork-first missions set in the same world. They are not the single-player campaign with extra players inserted. Their puzzles, roles and encounter pacing are designed for 2–4 players.

The first release is intentionally bounded. It aims for a polished, compact experience rather than an enormous open world.

# 2. Product vision and pillars

## 2.1 Vision statement

Create a distinctive horror experience in which the environment itself is unreliable, investigation is the main form of player agency, and communication becomes a gameplay skill in co-op.

## 2.2 Design pillars

### Pillar A — Geography is the mystery
The environment is not a passive backdrop. Architecture, routes, floor plans, room numbers, signs, sound and sightlines communicate story and gameplay information.

### Pillar B — Fear through uncertainty
Build tension through anticipation, absence, contradiction, sound, pacing and consequences. Use jump scares sparingly and never as the only source of fear.

### Pillar C — Investigation creates progress
Players observe, compare, record, test hypotheses and use tools. The game should reward curiosity and careful thinking rather than pixel hunting.

### Pillar D — Co-op changes the puzzle
Co-op missions require players to exchange information, divide responsibilities and coordinate. Every co-op mission must contain at least one mechanic that is meaningfully different with multiple players.

### Pillar E — Quality through controlled scope
A smaller number of excellent environments, encounters and interactions is better than a huge amount of repetitive content.

# 3. Originality and market position

The concept combines unreliable architecture, cartographic investigation and asymmetric perception. These ingredients have precedents across horror and puzzle games; we must not claim that no similar game exists. The intended distinction is the specific rule system: **the map is an active instrument, two spatial records can disagree, and the player must reason about the disagreement to change the route through the world.**

Before full production, create a playable mechanic prototype and compare it against existing titles. The prototype must answer:
- Is switching or comparing spatial records understandable?
- Does it create interesting decisions rather than confusion?
- Can a player solve a puzzle without guessing?
- Does co-op communication create memorable moments?
- Can the mechanic support a full campaign without becoming repetitive?

Do not market the game as “never done before” until the research and prototype support a defensible claim.

# 4. Setting and world

## 4.1 Location

The story takes place in **Nisma**, a fictional Egyptian coastal settlement. Nisma is not a real city and should not be presented as a disguised copy of a specific real neighbourhood.

The setting is contemporary. It should feel lived-in and recognisably Egyptian through architecture, signage, everyday objects, local routines, building materials, street layouts, soundscape and character behaviour. Avoid reducing Egyptian identity to ancient monuments, desert clichés or supernatural folklore stereotypes.

## 4.2 Main playable locations

The first release uses a compact connected area with a limited number of carefully authored locations:

1. **The Survey Office** — protagonist's initial base, records room, equipment bench and case board.
2. **The Seafront Blocks** — residential streets, small shops, service lanes and a public promenade.
3. **The Meridian Hotel** — a partially closed coastal hotel with repeated room layouts, service corridors and a sealed wing.
4. **The Old Waterworks** — maintenance tunnels, pumps, control rooms and an underground route.
5. **The Municipal Archive** — maps, planning documents, photographs and records that contradict one another.
6. **The Breakwater Station** — a remote coastal structure used for the late-game sequence.
7. **The Fold** — a non-Euclidean spatial region that reuses familiar architecture in altered combinations. It must have its own visual and audio rules.

These are proposed locations. Their final names, layout and cultural details must be reviewed during world-building.

## 4.3 World scale

This is not an open-world game. It is a **hub-and-level structure**:
- One small central hub.
- A sequence of authored mission spaces.
- Short connecting outdoor routes where they add atmosphere or narrative value.
- Controlled transitions to protect pacing and performance.

The player should feel that Nisma is larger than the playable area through distant views, ambient life, signage, maps and environmental storytelling.

# 5. Story and narrative

## 5.1 Narrative premise

A municipal survey archive in Nisma receives a set of updated building plans for a coastal block that officially contains no buildings. The plans include a floor that is absent from every current record. A survey team sent to verify the discrepancy disappears from contact, leaving behind a damaged field recorder and a hand-marked map.

The protagonist is brought in to reconstruct what happened. As the investigation continues, the protagonist discovers that the mismatch is not a simple clerical error: the town contains spaces that have been removed from its public record, and the Survey device can reveal traces of those spaces.

The story asks: **If a place is removed from every record, does it stop existing — and what happens to the people whose lives were tied to it?**

## 5.2 Protagonist

**Working role:** A practical field surveyor / records investigator with a personal connection to the missing survey team.

The protagonist should be capable and observant, not an action hero. Their motivation begins as a professional investigation and becomes personal through evidence discovered during the campaign.

Final name, biography, relationships and personal history remain to be written in the narrative bible before voice recording.

## 5.3 Supporting characters

- **Archive supervisor:** Assigns the investigation and provides context. Their reliability becomes a question.
- **Former site engineer:** Knows the infrastructure and can explain the physical systems, but avoids discussing one part of the project.
- **Local shopkeeper:** Provides ordinary human context and remembers changes that official documents deny.
- **Missing survey partner:** Present through recordings, notes and environmental traces. Their story is revealed gradually.
- **The Cartographer:** A title used in records for an unknown person or role connected to the earliest mapping anomalies. Not automatically the main antagonist.

Characters should have distinct voices, motives and incomplete knowledge. No character should exist only to explain lore.

## 5.4 Narrative themes

- Memory versus official records.
- What communities choose to preserve or erase.
- Trust, testimony and conflicting perspectives.
- The emotional meaning of ordinary places.
- The danger of treating a map as more truthful than the people who live somewhere.

## 5.5 Story structure

### Prologue — The Unlisted Floor
The protagonist receives the assignment, visits the Survey Office and examines the first contradictory plan. The first Survey interaction is introduced safely, without a major threat.

### Act I — The Wrong Address
The protagonist investigates the Seafront Blocks and Meridian Hotel. Familiar spaces begin to disagree with the plans. The player learns to identify stable landmarks and record discrepancies.

### Act II — The Missing Record
The investigation reaches the Municipal Archive and Old Waterworks. Evidence shows that the anomaly has a history and that previous investigators concealed important information. Threats become more active, but the player still relies on observation and route planning.

### Act III — The Fold
The player enters a larger spatial anomaly where two versions of the same place overlap. The Survey mechanic reaches its most complex form. The protagonist must decide what evidence to preserve and whom to trust.

### Epilogue — What Remains on the Map
A conclusive ending resolves the central mystery while leaving a limited amount of room for interpretation. The ending should be emotionally satisfying, not a sequel advertisement.

## 5.6 Narrative requirements

Before production, create:
- Full beat sheet for every act.
- Scene-by-scene outline.
- Character biographies and relationship map.
- Dialogue scripts and recording list.
- Environmental storytelling plan.
- Clue and reveal dependency chart.
- Ending logic and all required player-facing explanations.
- Cultural and language review for Egyptian details.

# 6. Core gameplay loop

1. Receive a lead or objective.
2. Enter an authored location.
3. Observe the environment and identify contradictions.
4. Use the Survey device to compare spatial records.
5. Gather physical evidence, audio, documents and landmarks.
6. Form a route or solve a spatial puzzle.
7. Navigate around or evade a threat.
8. Reach a safe point, update the case record and unlock the next lead.

The loop must alternate investigation, traversal, puzzle-solving, narrative discovery and tension. Avoid long stretches of repetitive key collecting.

# 7. Signature mechanic — The Survey

## 7.1 Device

A handheld field-survey instrument combining a compact display, map overlay, directional indicator, recorder and physical marking tools. Its design should look plausible as a modified professional device, not a magical smartphone.

## 7.2 Two spatial records

- **Current Record:** The visible, present-day layout.
- **Archived Record:** A recorded layout that does not fully match the present.

The Archived Record is not simply “the past.” It is a spatial record with gaps, contradictions and occasional impossible connections.

## 7.3 Player actions

- Toggle or compare the two records at authored points.
- Place a limited number of route markers.
- Record a short evidence note.
- Align landmarks between records.
- Use sound or environmental cues to verify whether a route is stable.
- Restore or disrupt a connection by completing a puzzle.

## 7.4 Rules and fairness

- The game must teach the mechanic before demanding mastery.
- Important puzzle information must be discoverable in the environment.
- Never hide a required solution behind an arbitrary timing window.
- Visual language must distinguish stable, altered and uncertain geometry.
- Provide accessibility options for contrast, subtitles and puzzle hint strength.
- Avoid making players stare at the device for most of the game.

# 8. Horror and threat design

## 8.1 Horror style

Psychological, environmental and supernatural mystery horror. The main fear source is uncertainty about space, evidence and perception.

## 8.2 Threat principles

Threats should be designed around the world rules and the Survey mechanic. Each threat needs:
- A clear sensory warning language.
- A readable set of behavioural rules.
- A way to avoid or escape it.
- A reason it belongs in the story.
- A distinct gameplay purpose.

## 8.3 Encounter categories

1. **Environmental pressure:** darkness, unreliable routes, distant movement and sound.
2. **Pursuit sequence:** a controlled escape with readable route choices.
3. **Observation encounter:** progress depends on watching or interpreting a pattern.
4. **Stealth traversal:** avoid drawing attention while navigating.
5. **Spatial anomaly:** architecture changes according to a defined rule.

Do not build a large roster of monsters. One or two well-developed threat systems are preferable to many shallow enemies.

## 8.4 Player defence

The core game is not a shooter. The player's primary tools are the Survey device, light, sound awareness, route knowledge and hiding or evasion. If any defensive tool is introduced, it must support the investigation theme and not turn encounters into combat.

# 9. Single-player campaign

## 9.1 Target

- First-person.
- One complete narrative campaign.
- Initial target: approximately 4–6 hours for a first playthrough.
- Save checkpoints and manual save points where appropriate.
- Difficulty and accessibility options.
- A complete ending.

## 9.2 Mission outline (provisional)

| Mission | Location | Main purpose |
|---|---|---|
| 0. The Unlisted Floor | Survey Office | Tutorial, first anomaly |
| 1. Wrong Address | Seafront Blocks | Learn environmental investigation |
| 2. Room 0 | Meridian Hotel | First major spatial puzzle |
| 3. Service Route | Hotel back-of-house | Introduce threat and route planning |
| 4. The Archive Copy | Municipal Archive | Reveal conflicting records |
| 5. Below the Tide Line | Old Waterworks | Infrastructure puzzle and escalation |
| 6. The Second Survey | Seafront / Archive | Revisit known places with changed rules |
| 7. The Fold | Spatial anomaly | Combine learned mechanics |
| 8. Final Record | Breakwater Station | Resolve the central mystery |
| 9. What Remains | Survey Office | Epilogue and ending |

This table is a mission skeleton, not a final script. Each mission needs objectives, beats, encounter timing, puzzle solution, failure/recovery rules, dialogue and asset lists.

# 10. Co-op experience

## 10.1 Product design

Co-op is a separate mission-based experience for **2–4 players**. It uses the same world, art direction, Survey system and lore, but missions are authored specifically for teamwork.

Do not promise that every single-player story scene supports co-op. The co-op experience must be coherent in its own right.

## 10.2 Co-op signature

Players can receive different spatial records or different pieces of evidence. One player may see a doorway in the Archived Record while another sees the Current Record. They must describe landmarks, place markers and coordinate actions to create a traversable route.

This is information asymmetry, not arbitrary blindness. Every player must have useful information and meaningful actions.

## 10.3 Co-op roles

Roles are temporary responsibilities, not locked character classes:
- **Mapper:** compares layout records and places route markers.
- **Recorder:** captures clues and manages evidence playback.
- **Operator:** interacts with power, doors and environmental controls.
- **Navigator:** verifies landmarks and guides the team through the physical space.

Players may swap responsibilities between mission stages.

## 10.4 Co-op mission rules

- Target 2–4 players, subject to network and performance testing.
- Private invite / join-code sessions.
- Drop-in only at safe mission boundaries for the first release.
- No player should be idle for long periods.
- No puzzle should require one specific role to be online if a player disconnects.
- Clear communication cues and optional pings.
- Difficulty should scale through puzzle coordination and encounter pacing, not simply more enemies.
- Mission completion, rewards and evidence records must be handled consistently for the party.

## 10.5 Initial co-op mission slate

| Mission | Team experience |
|---|---|
| C1. Split Survey | Players receive different floor plans and must establish a shared route |
| C2. The Relay Room | Players operate separated systems using spoken or marked information |
| C3. Four Landmarks | Team members verify different landmarks and reconstruct a route |
| C4. The Unstable Wing | Players coordinate movement through changing spatial records |
| C5. Last Transmission | A longer multi-stage expedition that combines the core mechanics |

These are initial designs. Each must be prototyped to prove that co-op adds a new experience instead of merely multiplying player count.

## 10.6 Networking principles

- Build the single-player interaction and mission systems so their state can later be networked.
- Keep authoritative mission state separate from visual presentation.
- Use stable network identifiers for interactable objects.
- Do not rely on client-only puzzle outcomes.
- Prototype co-op early after the core Survey mechanic is proven.
- Use Unity Netcode for GameObjects and Unity Lobby/Relay as the initial candidate stack, subject to a latency and hosting prototype.
- Do not build a dedicated server for the first prototype unless testing proves it is necessary.

# 11. Controls and camera

## 11.1 Default controls (PC)

| Action | Default |
|---|---|
| Move | WASD |
| Look | Mouse |
| Interact | E |
| Survey device | Q |
| Toggle record | Right Mouse Button or dedicated key |
| Light | F |
| Crouch | Left Ctrl |
| Sprint | Left Shift |
| Evidence / case file | Tab |
| Pause | Esc |
| Ping (co-op) | Middle Mouse Button |

All controls must be remappable. The final mapping will be tested for comfort and conflicts.

## 11.2 Camera

- First-person camera only for initial release.
- Stable head movement with adjustable intensity.
- Adjustable field of view and sensitivity.
- Optional reduced camera shake and motion effects.
- No forced motion effects that can cause discomfort.

# 12. Interaction, puzzle and evidence systems

## 12.1 Interactions

Use a consistent interaction language: inspect, collect, operate, record, mark and use. Avoid too many context-specific button combinations.

## 12.2 Puzzle design

Every puzzle must document:
- Player-facing goal.
- Information available before the puzzle.
- Required observations.
- Steps and valid solution.
- Feedback for correct and incorrect actions.
- Hint path.
- Co-op variation if applicable.
- Accessibility considerations.
- Recovery if the player leaves or reloads.

## 12.3 Evidence system

Evidence can include:
- Survey maps.
- Photographs.
- Audio recordings.
- Maintenance notes.
- Public notices.
- Physical landmarks.
- Character testimony.

The case board should connect evidence to leads without requiring the player to manually guess every possible combination.

# 13. Progression, saving and replay

## 13.1 Progression

Progress is driven by story chapters, new Survey functions, access to locations and evidence. Avoid meaningless XP grinds.

## 13.2 Saving

Single-player saves:
- Mission/chapter state.
- Player checkpoint.
- Collected key evidence.
- Puzzle state where appropriate.
- Accessibility and control settings.

Co-op saves:
- Host/session mission state.
- Shared mission completion.
- Player-specific settings.
- Clear rules for reconnecting and late joining.

## 13.3 Replay

- Chapter select after completion.
- Optional evidence completion.
- Co-op mission replay.
- Difficulty and accessibility settings.
- No loot-boxes, gambling mechanics or pay-to-win systems.

# 14. Art direction

## 14.1 Visual target

Grounded, cinematic realism within a deliberately controlled art budget. The game should look authored and cohesive rather than relying on maximum graphics settings.

## 14.2 Environment language

- Contemporary Egyptian coastal architecture.
- Sun-faded paint, concrete, tile, metal shutters, maintenance signage and everyday objects.
- Humid coastal atmosphere, salt wear, wind, distant traffic and sea ambience.
- Restrained supernatural distortions that preserve recognizable landmarks.
- Strong composition and lighting; avoid excessive fog used to hide unfinished environments.

## 14.3 Character direction

A small cast with believable clothing, proportions and animation. Characters should reflect a range of contemporary Egyptian lives without stereotypes.

## 14.4 Asset quality rules

Every production asset must have:
- Source and license record.
- Scale and pivot standards.
- Naming convention.
- Texture resolution budget.
- LOD or simplification plan where needed.
- Collision plan.
- Performance cost recorded.
- Visual review in the target scene.

# 15. Audio direction

Audio is a core gameplay system.

- Layered coastal ambience.
- Building-specific room tone.
- Directional sound cues for spatial anomalies.
- Carefully mixed footsteps and surface materials.
- Sparse music; use silence deliberately.
- Clear co-op voice communication support, with text/ping alternatives.
- Subtitles for dialogue and important sound cues.

Do not use random loud stingers as a substitute for sound design. Record, create or license every sound with documented rights.

# 16. Technical design

## 16.1 Engine

Recommended: **Unity 6 LTS with URP**.

Reasons:
- More realistic fit for the current GTX 1650 4 GB / 16 GB RAM development PC than a UE5 Lumen/Nanite-first workflow.
- C# codebase and existing GitHub work.
- URP supports scalable lighting and rendering settings.
- Unity provides a supported GameObjects networking path for small-session co-op.

Unreal Engine remains a possible future choice if the project scope and hardware change. It is not the recommended starting point for this PC.

## 16.2 Rendering

- URP Forward renderer as the initial baseline.
- Baked or mixed lighting for static environments.
- One carefully controlled real-time key light where possible.
- Selective shadows and limited shadow distance.
- Reflection probes and simple planar/reflection solutions only where needed.
- LODs, occlusion culling and GPU instancing where appropriate.
- Compressed textures and sensible texture atlases.
- No dependency on Lumen, Nanite or path tracing.
- Scalable quality presets.

## 16.3 Performance targets

Initial development gates (targets, not guarantees):
- 720p Low/Medium: stable 30 FPS on the current PC as an early compatibility goal.
- 1080p Low/Medium: stretch goal after profiling.
- Release target: stable performance on a published minimum-spec PC, to be defined from actual testing.
- Measure average frame rate, 1% lows, CPU/GPU frame time, RAM, VRAM, load times and hitching.

Do not claim a performance target is met until tested in a real build.

## 16.4 Code architecture

Separate systems into:
- Core: game state, events, configuration and scene flow.
- Player: movement, camera and interaction.
- Survey: map layers, spatial anchors, markers and evidence.
- World: doors, lights, power, environmental state and level logic.
- Puzzle: puzzle state, conditions and feedback.
- Threat: perception, state machines and encounter control.
- Narrative: dialogue, triggers, evidence and chapter progression.
- Save: versioned save data and migration.
- Audio: ambience, sound events and snapshots.
- UI: HUD, case board, settings and accessibility.
- Networking: sessions, replicated state, ownership and reconnection.
- Tools: editor validation and content checks.

Keep content data-driven where practical. Avoid a single giant manager script.

## 16.5 Multiplayer architecture

The co-op prototype should test:
- 2-player and 4-player sessions.
- Host migration or explicit host-loss handling decision.
- Player movement replication.
- Shared interactables.
- Different Survey records per player.
- Puzzle authority and state synchronization.
- Disconnect/reconnect.
- Latency and packet loss behaviour.
- Session privacy and invite flow.

Do not promise host migration until implemented and tested.

# 17. Accessibility and user experience

Required considerations:
- Full subtitles and speaker labels.
- Separate dialogue, ambience, effects and music volume.
- Remappable keyboard and mouse controls.
- Mouse sensitivity and field-of-view settings.
- Adjustable camera shake and head bob.
- Optional reduced flashing and reduced motion.
- High-contrast interaction and Survey markers.
- Hint assistance for critical puzzles.
- Color should never be the only way to communicate puzzle information.
- Co-op ping and text alternatives to voice chat.

# 18. Content, ratings and store readiness

- No real-world private locations or personal data.
- No use of copyrighted characters, brands, music or assets without permission.
- Maintain a third-party asset and license register.
- Prepare content descriptions and age-rating questionnaire honestly.
- Store page, trailer, screenshots and press kit must represent actual gameplay.
- Platform publishing and payment arrangements must be handled by an eligible adult where required.

# 19. Scope and production boundaries

## 19.1 First commercial release target

A focused premium PC game:
- 4–6 hour single-player campaign target.
- 5 co-op missions for 2–4 players as a target.
- A small, highly detailed set of connected locations.
- One signature Survey system.
- One or two polished threat systems.
- Full settings, accessibility, save/load and localisation-ready text.
- No open world.
- No vehicles.
- No crafting grind.
- No competitive PvP.
- No live-service requirement.
- No procedural endless map.
- No console launch commitment until PC release is stable.

## 19.2 Explicitly out of scope for version 1

- Large open-world town simulation.
- Hundreds of NPCs.
- Complex traffic.
- Weapon-focused combat.
- Procedural story generation.
- Player housing or economy simulation.
- Dedicated server infrastructure.
- User-generated levels.
- VR.
- Console certification.

# 20. Production roadmap and gates

## Phase 0 — Pre-production
Deliverables:
- Approved GDD.
- Story bible and mission beat sheet.
- Visual reference board.
- Audio reference board.
- Technical risk register.
- Asset and licensing policy.
- Project repository structure.

Gate: the game can be explained clearly in one paragraph, and the signature mechanic has a testable specification.

## Phase 1 — Core mechanic prototype
Build one greybox room and corridor with:
- First-person movement.
- Survey device.
- Two spatial records.
- One simple spatial puzzle.
- One clear success/failure feedback loop.

Gate: players understand the mechanic and find it interesting without a long explanation.

## Phase 2 — Co-op proof of concept
Build a small 2-player test:
- Two different Survey records.
- Shared puzzle state.
- Voice-independent markers/pings.
- Join and leave handling.
- Latency test.

Gate: co-op adds meaningful teamwork and remains understandable.

## Phase 3 — Vertical slice
Build one polished 15–25 minute segment containing:
- Final-quality environment target.
- A complete investigation loop.
- One puzzle.
- One threat encounter.
- Narrative scene.
- Audio and lighting pass.
- Save/load.
- Performance capture.

Gate: visual, audio, gameplay and performance quality are good enough to represent the final product.

## Phase 4 — Full production
Create remaining campaign locations, missions, characters, threats, puzzles, dialogue, audio and co-op missions.

Gate: all content is playable from start to finish in development builds.

## Phase 5 — Alpha
All major features present. Focus on completion, bug fixing, mission pacing and network stability.

## Phase 6 — Beta
Content lock. Optimisation, compatibility, accessibility, localisation, save migration, network testing and external playtests.

## Phase 7 — Release candidate
Final builds, store assets, legal/licensing review, crash testing, backups and release checklist.

# 21. Testing and quality assurance

Every mission must pass:
- First-time player comprehension test.
- Puzzle solvability test without developer hints.
- Checkpoint and save/load test.
- Restart and scene transition test.
- Low-spec performance test.
- Audio/subtitle test.
- Accessibility settings test.
- Co-op host/client test where applicable.
- Disconnect and reconnect test.
- No softlocks or progression blockers.

Maintain a bug tracker with severity:
- Blocker: prevents progression or launch.
- Critical: major crash, save loss or network failure.
- Major: serious gameplay or presentation issue.
- Minor: limited defect.
- Polish: non-blocking improvement.

# 22. Risks and mitigation

| Risk | Mitigation |
|---|---|
| Signature mechanic becomes confusing | Prototype early; teach through safe examples |
| Co-op doubles production scope | Separate mission set; reuse core systems and locations intelligently |
| GTX 1650 limits visual ambition | URP, baked lighting, controlled geometry and profiling |
| AI assets look inconsistent | Use AI for drafts; manually clean, retopologise and art-direct final assets |
| Networking consumes too much time | Prove 2-player networking before building many missions |
| Story becomes too abstract | Tie every reveal to characters, places and understandable evidence |
| Scope grows uncontrollably | Enforce out-of-scope list and milestone gates |
| Asset licensing becomes unclear | Maintain source, licence, attribution and commercial-use records |

# 23. Success criteria

The project is successful when:
1. Players can describe the Survey mechanic after playing.
2. The single-player story reaches a satisfying conclusion.
3. Co-op missions create communication moments players remember.
4. The environment feels distinctive and culturally grounded.
5. Performance is stable on the declared minimum specification.
6. Every shipped asset has a documented source and usage right.
7. The team can finish, test and support the game without relying on unverified AI-generated output.

# 24. Decisions still open

These must be resolved during pre-production, not silently assumed:
- Final game title.
- Final protagonist identity and personal connection.
- Exact cause and rules of the spatial anomaly.
- Whether the co-op story is set before, during or after the single-player campaign.
- Final number of co-op missions.
- Voice acting languages and subtitle languages.
- Final price and release date.
- Minimum and recommended PC specifications.
- Whether co-op is included in the base game at launch or follows after the single-player release.

# 25. Immediate next actions

1. Review and approve the core premise.
2. Write the complete narrative bible.
3. Write the mission-by-mission campaign design.
4. Write the five co-op mission design documents.
5. Produce a visual and audio reference bible.
6. Create the technical prototype specification.
7. Only then begin Unity project setup and implementation.

**Current truth:** This document is a design draft. No game scene, playable build, final art, networked mode or performance result is being claimed as complete.
