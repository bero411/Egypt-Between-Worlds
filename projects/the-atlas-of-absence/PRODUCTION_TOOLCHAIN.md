# Production Toolchain — The Atlas of Absence

**Goal:** Build a high-quality PC horror game using a low-cost, controlled toolchain.  
**Principle:** Use free tools first. Pay only when a specific production bottleneck justifies it.

## 1. Recommended stack

| Task | Primary tool | Cost approach | Why |
|---|---|---|---|
| Game engine | Unity 6 LTS + URP | Unity Personal, subject to eligibility | Best fit for current PC and C# workflow |
| Code editor | Visual Studio Community or VS Code | Free options | C# editing, debugging and project navigation |
| Version control | Git + GitHub | Free tier initially | Source history, issues, reviews and backups |
| 3D modelling | Blender | Free/open source | Custom environment props, UVs, retopology, collision and final cleanup |
| 2D concept / paint | Krita | Free/open source | Concept paintovers, texture drafts and UI art |
| AI concept images | ChatGPT image generation | Use available allowance | Moodboards, visual exploration and paintover references |
| AI 3D drafts | Meshy or Tripo | Free tiers for evaluation; paid rights may be needed | Rapid blockout props and shape exploration |
| Character animation | Mixamo | Free service; check current terms | Prototype humanoid animation |
| Audio editing | Audacity | Free/open source | Clean and edit recorded sound |
| Advanced game audio | FMOD Studio | Indie terms may allow free use if eligible | Adaptive ambience and layered audio, later if needed |
| Documentation | Markdown in GitHub | Free | GDD, mission specs, asset register and technical notes |
| Planning | GitHub Projects / Issues | Free tier initially | Milestones, tasks, bug tracking and reviews |

## 2. Engine decision

### Recommended: Unity 6 LTS + URP

Use Unity's Universal Render Pipeline, not HDRP, for the first release. The target PC has a GTX 1650 with 4 GB VRAM and 16 GB system RAM. The game should be designed around scalable lighting, baked or mixed lighting, controlled shadow use, LODs, compressed textures and authored environments.

Unity's official Unity 6 system requirements list DX10/DX11/DX12 or Vulkan-capable GPUs and recommend at least 8 GB RAM for the Editor. This does not guarantee that a complex project will run smoothly; project complexity and actual profiling determine performance.

Official references:
- Unity Personal: https://unity.com/products/unity-personal
- Unity 6 system requirements: https://docs.unity.com/en-us/engine/6000.0/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements

Unity Personal is free for eligible individuals and small organisations below the stated $200,000 revenue/funding threshold. Recheck current terms before commercial release.

### Why not Unreal Engine 5 first?

Unreal can produce excellent visuals, but Epic's current recommended hardware specification lists 32 GB RAM and 8 GB or more graphics memory. The GTX 1650 4 GB and 16 GB RAM are below that recommendation. This does not mean Unreal cannot open; it means a UE5 Lumen/Nanite-first workflow is a poor fit for the current development machine.

Official reference:
- https://dev.epicgames.com/documentation/en-us/unreal-engine/hardware-and-software-specifications-for-unreal-engine

### Why not Godot?

Godot is free and open source under the MIT licence. It is a strong option for lightweight 2D and many 3D projects. For this particular target — a cinematic first-person 3D game with an intended co-op mode — Unity has the more suitable combination of workflow, ecosystem and documented networking options for this project.

Official reference:
- https://godotengine.org/license/

Do not switch engines repeatedly. Select Unity 6 LTS + URP unless a technical prototype proves a serious blocker.

## 3. AI tools and what they are actually good for

### ChatGPT — design, coding and production assistant
Use it for:
- GDD, story bible, character and mission design.
- C# scripts and code reviews.
- Debugging explanations and test plans.
- Unity editor workflows and documentation.
- Concept prompts, UI copy, localisation drafts and production checklists.
- Reviewing GitHub changes and keeping documents consistent.

Limitations:
- Generated code must be compiled and tested in Unity.
- It cannot guarantee that a scene, animation or network feature works without a real build and test.
- It should not invent asset licences, performance results or completed work.

### Meshy — AI 3D asset generation
Best use:
- Early prop prototypes.
- Background objects and shape exploration.
- Generating a starting mesh that an artist cleans in Blender.

Important:
- The free tier's outputs use CC BY 4.0 and require attribution for commercial use.
- Paid plans provide different commercial/private licensing terms. Check the exact terms attached to the plan and asset at creation time.
- Do not use generated meshes as final game-ready assets without checking topology, UVs, materials, scale, collisions, texture memory and visual consistency.
- Do not upload reference images unless you have the rights to use them.

Official references:
- https://www.meshy.ai/pricing
- https://docs.meshy.ai/en/webapp/pricing

### Tripo — AI 3D generation
Best use:
- Compare generated blockout props and reference meshes.
- Rapid visual exploration, not automatic final asset production.

Important:
- The free plan is listed as non-commercial use on the official pricing page.
- Commercial use requires a plan with appropriate commercial rights.
- Recheck terms before using any output in a paid game.

Official reference:
- https://www.tripo3d.ai/pricing

### Mixamo — animation prototyping
Useful for placeholder humanoid characters and animation tests. Adobe states that Mixamo is free and permits use of its characters and animations in personal and commercial game projects, subject to its stated terms. Confirm current terms before shipping.

Official reference:
- https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html

### AI image generation
Use generated images for:
- Moodboards.
- Lighting and composition studies.
- Environment concept references.
- Prop shape exploration.
- Marketing concept exploration only after the final game visuals exist.

Do not treat a generated image as a finished 3D asset, a production-ready texture, or proof that the scene can be built at the same quality.

## 4. Audio

Start with Unity's built-in audio tools and Audacity. Do not add an advanced middleware dependency until the sound design requires it.

FMOD is a later option for adaptive ambience and layered audio. FMOD lists an Indie licence as free for qualifying projects with a development budget under $600,000 and annual company revenue under $200,000. Check eligibility and the current licence before commercial distribution.

Official reference:
- https://www.fmod.com/licensing

## 5. Multiplayer tools

Recommended candidate stack:
- Unity Netcode for GameObjects.
- Unity Lobby for finding/creating sessions.
- Unity Relay for connecting players without running a dedicated server.

Netcode for GameObjects is designed as a high-level networking library for smaller GameObject-based multiplayer games. This fits the proposed 2–4 player co-op target better than starting with a large-scale server architecture.

Official references:
- https://docs.unity.com/en-us/multiplayer/netcode/netcode
- https://docs.unity.com/en-us/multiplayer

Do not integrate all multiplayer services immediately. First prove the Survey mechanic locally, then run a two-player network prototype, then expand to four players.

## 6. GitHub workflow

Keep the project source and documents in GitHub:
- GDD and narrative bible.
- Mission specifications.
- Technical architecture.
- Source code.
- Asset register and licence records.
- Bug reports and milestone tasks.

Use Git LFS for large binary assets only when necessary. Do not commit large generated textures, videos or raw audio files directly into normal Git history. Keep a clear folder structure and frequent small commits.

## 7. Low-cost policy

### Start free
- Unity Personal (if eligible).
- Blender.
- Krita.
- Audacity.
- Git and GitHub.
- VS Code or Visual Studio Community.
- ChatGPT within available access.
- Mixamo for prototypes.
- Free AI 3D tiers for evaluation only, with licence tracking.

### Pay only when needed
- AI 3D plan with commercial rights and enough downloads.
- Audio middleware or sound libraries.
- Carefully selected asset packs.
- Steam Direct submission fee when the product is ready to publish.

Steam Direct currently lists a $100 USD fee per app. The fee is recoupable after the product reaches $1,000 USD in adjusted gross revenue under Steam's rules. Do not pay this during pre-production.

Official reference:
- https://partner.steamgames.com/doc/gettingstarted/appfee

## 8. Hardware-aware art pipeline

Current development PC:
- AMD Ryzen 5 4600G.
- NVIDIA GTX 1650 4 GB.
- 16 GB RAM.
- 512 GB NVMe SSD.
- 1 TB HDD.

Production rules:
- Keep the Unity project and active cache on the NVMe SSD.
- Store archived references, backups and large source assets on the HDD.
- Use 1K textures as the common baseline; reserve 2K for hero assets when justified.
- Avoid large numbers of unique 4K textures.
- Bake static lighting where possible.
- Use LODs and simple collision meshes.
- Profile each representative environment.
- Keep the editor and game build open only with the tools needed for the current task.
- Do not assume AI-generated models are optimised.

## 9. What we should install, and when

**Do not install everything now.** The project is still in pre-production.

When the GDD and mechanic specification are approved:
1. Unity Hub and the selected Unity 6 LTS editor.
2. Visual Studio Community or configure VS Code for Unity C#.
3. Blender.
4. GitHub Desktop only if the user wants a visual Git interface; Git CLI is already installed.
5. Audacity when audio prototyping begins.
6. AI 3D services only when we have a specific asset to test.

Unity installation should be planned around available SSD space and download quota. Avoid downloading Unreal Engine or multiple large engine versions.

## 10. Production truth

No AI service can reliably turn a written prompt into a finished, polished, commercial-quality 3D horror game with correct gameplay, art consistency, story, networking, optimisation and QA.

The practical pipeline is:
**Design → prototype → create/reference assets → clean and optimise in Blender → integrate in Unity → test → revise.**

AI accelerates individual steps. It does not remove the need for design decisions, technical integration, testing, licensing checks or human art direction.
