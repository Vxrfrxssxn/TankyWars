# Jungle Tank Wars — Architecture & Phased Delivery Plan

> A 3D, mission-based **tank-combat game** built from scratch in **Unity** for school. You drive a tank with **tank-style hull controls**, aim an **independently-rotating turret**, fire **physical shells**, and clear **mission objectives** in a jungle setting. A self-built homage to the classic mission-based tank shooter *Desert Thunder* — *inspiration only*. Architected from day one so two beginners on two operating systems can build it **without drowning in Unity scene-merge conflicts**, by building the smallest fun thing first (greybox vertical slice) and layering content and art on top.

**Status:** Planning. No gameplay code yet.
**Team:** Viktor ([@1mp3ctz](https://github.com/1mp3ctz), lead, macOS / Apple Silicon) · Andreas ([@Vxrfrxssxn](https://github.com/Vxrfrxssxn), Windows)
**Unity (LOCKED):** `6000.0.76f1` (LTS) · **Render pipeline:** URP · **Skill level:** Unity Junior Programmer Pathway ~Unit 4
**Tracking:** Linear — team *Unity Ficker*, project *Jungle Tank Wars*

This README is the **Epic** — the whole plan in one place. Each phase also lives as a standalone doc in [`docs/phases/`](docs/phases/). Game vision/scope: [`docs/GAME_DESIGN.md`](docs/GAME_DESIGN.md). Contributor + AI-agent rules: [`AGENTS.md`](AGENTS.md) / [`CLAUDE.md`](CLAUDE.md).

---

## 0. Read this first — four honest corrections before we start

1. **Scope is the thing that kills student game projects — not difficulty.** *Desert Thunder* was made by a professional studio. We are two early-beginners (we know C# basics, components, prefabs, Rigidbody; we do **not** yet know events, ScriptableObjects, state machines, NavMesh, coroutines, or editor tooling). We are **not** rebuilding Desert Thunder. We are shipping a small, honest homage that *plays* like a tank game and is **done on time**. Every decision below is biased toward *finishing*, not toward impressing anyone.

2. **"Vertical slice first" is not a slogan — it is the whole strategy.** The first playable milestone is **one tank + one enemy + one objective in one greybox level** that is genuinely fun for 30 seconds (Phase 4). If we hit that, we have a gradeable game even if everything after slips. Most beginner projects die because they build a menu, an inventory, three enemy types, and a save system *before* the core loop is fun. We invert that.

3. **Art is a bottomless time-sink, and neither of us is an artist.** All gameplay is built and validated with **grey Unity primitives first**. Art is a *separate, late, time-boxed phase* (Phase 6) and it must **never block gameplay**. Realistic art plan: simple low-poly (a tank is genuinely stretched boxes + cylinders with decent materials), a 3–5 prop kit reused everywhere. If art time runs out, **"greybox with nice materials" is an acceptable shipping state**. Budget art honestly or it eats the deadline.

4. **NavMesh is not required and probably never will be.** "Enemy AI" for our MVP is a **hand-rolled `enum` state machine** (`patrol → detect → aim → fire`) with enemies that sit still or walk between two hand-placed waypoints. NavMesh is a real step up in difficulty and our levels don't need pathfinding around obstacles. Default answer to "should we add NavMesh?": **no.** Revisit only if a later mission genuinely proves it necessary.

> Version-specific Unity API names below are **"verify before implementing"** (do a quick Unity 6 docs/Context7 pass first), not gospel.

---

## 1. Executive Summary + Scope

**Summary.** A small, genuinely-playable 3D tank game: drive + independently-aiming turret + shooting + a health/damage system + one simple-AI enemy, proven first as a **greybox vertical slice**, then expanded to **3 short missions** and given a **self-made low-poly art pass**, shipping as builds on both Windows and macOS. Engineered around **prefab-everything + additive scenes + one-owner-per-scene** so two people rarely touch the same `.unity` file.

**In scope (MVP — what we commit to shipping):**
- One drivable player tank: hull movement + independently-aiming turret.
- Shooting (physical projectile shells), a health/damage system, hit feedback.
- One enemy tank with a hand-rolled state machine (patrol → detect → aim → fire); a stationary-turret variant for free.
- **Vertical slice:** one small greybox level, one objective, win + lose states, a minimal HUD.
- **Content:** vertical slice + **2 more short missions** (3 levels total), missions defined as data assets.
- A **time-boxed** self-made low-poly art + light audio pass, applied only after gameplay works in greybox.
- Builds that run on **both Windows and macOS (Apple Silicon)**.

**Explicit non-goals (MVP):**
- **No multiplayer / networking** of any kind.
- **No NavMesh** pathfinding (unless Phase 5 proves we truly need it; default: no).
- **No save/load, settings menus, controller remapping.**
- **No cutscenes, dialogue, story branching, voice acting.**
- **No procedural generation, destructible terrain, realistic tank physics** (tracks/suspension — we fake it).
- **No mobile/console builds. No inventory, upgrades, or multiple weapons.**
- **No new Input System** for the MVP — old Input Manager (already known) unless we hit a wall.

> If we finish the vertical slice + 3 missions + a basic art pass, **that is a complete, gradeable, shippable game.** Everything beyond it is bonus.

---

## 2. Recommended Architecture

### 2.1 ASCII overview — runtime data flow

```
                         Input (keyboard + mouse)
                                   │
                ┌──────────────────┼───────────────────┐
                ▼                  ▼                    ▼
        ┌──────────────┐   ┌──────────────┐     (mouse ray → ground point)
        │TankController│   │  TurretAim   │◄────────────┘
        │ hull drive/  │   │ rotate turret│
        │ rotate (RB)  │   │ toward aim   │
        └──────────────┘   └──────┬───────┘
                                   ▼
                            ┌─────────────┐   spawn    ┌────────────┐
                            │WeaponSystem │ ─────────► │ Projectile │
                            │ fire+cooldwn│            │ (RB shell) │
                            └─────────────┘            └─────┬──────┘
                                                   OnCollisionEnter
                                                   calls TakeDamage()
                                                             ▼
                                                       ┌──────────┐
                                                       │  Health  │
                                                       │ HP, hit  │
                                                       │ feedback │
                                                       └────┬─────┘
                                                            │ OnDied (C# event)
                  ┌─────────────────────────────────────────┘
                  ▼
          ┌────────────────┐  objective met   ┌─────────────┐
          │ MissionManager │ ───────────────► │ GameManager │
          │ counts enemies/│                  │ Playing/Won/│
          │ checks targets │                  │ Lost; loads │
          └────────────────┘                  │ scenes      │
                                              └──────┬──────┘
                                          OnGameWon / OnGameLost (events)
                                                     ▼
                                               ┌──────────┐
                                               │   HUD    │  health bar,
                                               │ (Canvas) │  objective text,
                                               └──────────┘  win/lose panels

  SCENES (additive):  [ Persistent: GameManager · MissionManager · HUD ]
                          + loaded alongside +
                      [ Level_01 | Level_02 | Level_03  — geometry only ]
```

Read it top-to-bottom: input drives the tank, the gun spawns a shell, the shell hurts a `Health`, death **bubbles up** through the mission manager → game manager → HUD via C# events.

### 2.2 Project / scene layout (the collaboration decision, concretely)

```
JungleTankWars/
├── Assets/
│   ├── Scripts/        # C# — one responsibility per file, namespace JungleTankWars
│   ├── Prefabs/        # tanks, projectiles, props, spawn markers — EDIT THESE, not scenes
│   ├── Scenes/
│   │   ├── Bootstrap.unity     # loads Persistent + a level. Tiny.
│   │   ├── Persistent.unity    # GameManager, MissionManager, HUD. (Viktor-owned)
│   │   ├── Level_01.unity       # geometry + spawn points only. (Andreas-owned)
│   │   ├── Level_02.unity       # (Andreas-owned)
│   │   └── Level_03.unity       # (Viktor-owned)
│   ├── Materials/
│   ├── Art/            # models, textures (LFS-tracked) — Phase 6
│   └── Missions/       # MissionData ScriptableObject assets — Phase 5
├── Packages/           # Unity manifest + lock (versioned)
├── ProjectSettings/    # versioned
└── docs/               # GAME_DESIGN.md + phases/
```

**The rule that keeps two people sane:** shared *systems* live in `Persistent` (changes rarely, one owner); *gameplay* lives in per-level scenes (one owner each, at a time). Everything reusable is a **prefab**. Mission config is **ScriptableObject assets**, not scene data. Result: Viktor and Andreas almost never edit the same `.unity` file → almost no scene-merge conflicts. **This is the single most important structural decision in the project.**

### 2.3 Key engineering decisions (with beginner-honest justification)

| Decision | Choice | Why (for us) | Fallback |
|---|---|---|---|
| **Hull movement** | Rigidbody `MovePosition`/`MoveRotation` in `FixedUpdate` | We already learned Rigidbody; projectiles/collisions use physics anyway; mixing transform-movement with physics colliders causes the classic beginner tunneling/jitter bug. | Transform movement (only if physics fights us) |
| **Turret aim** | Turret is a **child object** rotating only on Y toward a mouse-ray ground point | Decoupled turret is the genre's signature feel; child-transform rotation is simple and visual. | — |
| **Firing** | **Projectile shells** (Rigidbody + `OnCollisionEnter`) | Visible, dodgeable shells *are* the tank-game feel and teach collision handling we need. Only marginally harder than raycast. | **Raycast hitscan** if projectile collisions prove flaky |
| **Damage** | Direct call: `Projectile` → `health.TakeDamage(n)` | Simplest robust thing; no indirection to debug. | — |
| **Game-state signals** | **C# events** (`OnDied`, `OnGameWon`, `OnGameLost`) | Lets `Health` announce death without knowing who cares (HUD, mission manager). The alternative — every script poking every other via `GetComponent` — becomes spaghetti fast. | — |
| **Enemy AI** | Hand-rolled `enum` state machine (`switch` in `Update`) | "AI" a beginner can read: it's just an if/switch over a state variable. No new framework. | — |
| **Pathfinding** | **None** (waypoint `MoveTowards`) | Levels don't need obstacle navigation. | NavMesh (only if proven necessary) |
| **Mission config** | **ScriptableObject** `MissionData` assets | Each mission is a separate `.asset` file → zero scene-merge conflicts, clean ownership. The one "advanced" concept that pays for itself in collaboration. | Hardcoded (rejected — brittle, merge-hostile) |
| **Input** | Old **Input Manager** | Already known; new Input System is an extra concept we don't need. | New Input System (only if needed) |

### 2.4 Hardware & cross-platform reality

- **Viktor's fanless 16GB M3 Air** is fine for a small low-poly game but **throttles under sustained load** — keep scenes light, don't pin background processes (Ollama models, heavy statusline) while in Play mode. (See the JARVIS thermal lesson: this machine lags when overloaded; a reboot clears it.)
- **Each person builds and trusts only their own OS:** Viktor builds/tests macOS (Apple Silicon native), Andreas builds/tests Windows.
- **Filename casing matters:** macOS is effectively case-insensitive, Windows too but Git is case-sensitive — **match asset filename casing exactly** in any string references, or it breaks on the other machine. Never create `Tank.png` and `tank.png`.
- **Never hardcode paths or `\` separators** — use Unity APIs (`Application.dataPath`, `Path.Combine`).
- **Keep the same exact Unity version** (`6000.0.76f1`) on both machines; mismatched versions create noisy, avoidable diffs.

---

## 3. Collaboration Model (our "threat model" is scene-merge conflicts)

The biggest operational risk for a two-person Unity team isn't bugs — it's **two people corrupting a binary-ish scene file at once**. We treat conflict avoidance like a security model: identify the asset, the threat, and the primary control.

| Asset | Threat | Primary control |
|---|---|---|
| `.unity` scene files | Two people edit the same scene → ugly/unmergeable conflict | **One owner per scene at a time** + **additive scenes** so shared systems and gameplay live in different files. Announce in chat before touching a shared scene. |
| Prefabs | Same prefab edited twice | Prefab-everything keeps edits in small `.prefab` files; still coordinate on hot prefabs (the player tank). |
| `.meta` files | Orphaned/missing `.meta` breaks the project for the other person | **Always commit the `.meta` with its asset.** Never delete `.meta` by hand. `Visible Meta Files` is on. |
| Mission/level config | Editing shared config in a scene | Config lives in **ScriptableObject assets** (one file per mission), authored independently. |
| Binary assets (models, textures, audio) | Repo bloat / blown LFS budget | **Git LFS** for binaries; keep textures small, audio compressed. Free GitHub LFS ≈ **1 GB storage + 1 GB bandwidth/month** — don't commit Blender backups or build outputs; re-cloning repeatedly burns bandwidth. |
| `main` branch | Broken `main` blocks the other person | **Branch per feature + PR reviewed by the other person. No self-merge to `main`. Keep `main` launch-able.** Never `git push --force`. |
| Cross-platform breakage | Works on Mac, breaks on Windows (paths, casing) | No hardcoded paths; exact filename casing; **each person builds/tests on their own OS regularly**, not just at the end. |

**Ownership split (clean, minimal overlap):**
- **Viktor:** project setup, `Persistent` scene, `GameManager`, `MissionManager`, `Health` + events, HUD, `Level_03`, macOS builds, packaging.
- **Andreas:** `TurretAim`, `WeaponSystem`, `Projectile`, `EnemyAI`, `Level_01` & `Level_02`, Windows builds.
- **Paired:** the Phase 4 integration (managers meet level), code reviews, art props.

**Daily workflow:** `git pull origin main` → `git checkout -b feature/<name>` → small commits (`feat:`, `fix:`, `art:`, `docs:`, `chore:`) → push → PR → **other person reviews + merges** → delete branch. Smart Merge (`setup-unity-merge.sh`) is the *safety net*, not the plan — we avoid conflicts rather than rely on merging them.

**"Before you touch a shared scene" rule:** announce it in chat ("editing Persistent now"), confirm the other person isn't in it, change it on a branch, PR it, then release the "lock."

---

## 4. Phased Plan (each phase = a doc in `docs/phases/` + a Linear issue)

Build → verify in-editor → only then start the next. Effort is **calendar time for two part-time students**, padded (beginners routinely take 2–3× their first estimate).

| Phase | Title | New concept(s) taught | Likely owner | Effort |
|---|---|---|---|---|
| [P0](docs/phases/phase-0-foundation.md) | Setup, Conventions & Greybox Sandbox | Git/Unity hygiene, folder & scene conventions | Viktor (Andreas verifies on Windows) | ~0.5–1 wk |
| [P1](docs/phases/phase-1-tank-movement.md) | Tank Hull Movement (greybox) | Rigidbody `MovePosition`/`MoveRotation` | Viktor | ~0.5–1 wk |
| [P2](docs/phases/phase-2-turret-shooting.md) | Turret Aim + Shooting + Destructible Target | Child-transform rotation, Instantiate+launch projectiles | Andreas | ~1–1.5 wk |
| [P3](docs/phases/phase-3-health-enemy-ai.md) | Health/Damage + One Enemy with Simple AI | **C# events/delegates**, hand-rolled state machine | Viktor (Health), Andreas (AI) | ~1.5–2 wk |
| [P4](docs/phases/phase-4-vertical-slice.md) | **VERTICAL SLICE** (level, objective, win/lose, HUD) | Additive scene loading, event-driven UI | Paired | ~1.5–2 wk |
| [P5](docs/phases/phase-5-missions.md) | Content: 2–3 Missions + Mission System | **ScriptableObjects** | Andreas (L2), Viktor (L3 + data) | ~1.5–2 wk |
| [P6](docs/phases/phase-6-art-audio.md) | Art Pass: Low-Poly Jungle + Tank + Audio | Blender low-poly basics, materials, particles, `AudioSource` | Art lead + bug-fixer | ~1–2 wk (time-boxed) |
| [P7](docs/phases/phase-7-build-ship.md) | Build, Cross-Platform Test & Package | Unity build settings, platform gotchas | Each on own OS | ~0.5–1 wk |

**Total realistic timeline:** ~9–13 weeks part-time. **Cut order under deadline pressure:** drop the 3rd mission (ship 2) → shrink Phase 6 to "nice materials on greybox." **Never cut Phase 4.**

### Phase summaries

**Phase 0 — Setup, Conventions & Greybox Sandbox.** Both machines build the project identically; conventions written down *before* feature code. Confirm Unity `6000.0.76f1`, project settings (`Visible Meta Files`, `Force Text`), LFS + Smart Merge; create folder structure (`Scripts/ Prefabs/ Scenes/ Materials/ Art/ Missions/`); commit the four doc files; make a throwaway `Sandbox` scene for experiments. **Done:** both clone, open, enter Play mode with no console errors; a trivial commit + PR round-trips with correct `.meta` handling. **Teaches:** Git/Unity hygiene, naming conventions, the additive-scene plan. No new C#.

**Phase 1 — Tank Hull Movement.** Drive a cube-and-cylinder "tank" around a flat plane with tank-style controls. Deliverables: ground plane, player-tank prefab (primitives), `TankController` using `Rigidbody.MovePosition`/`MoveRotation` in `FixedUpdate`. **Done:** WASD/arrows drives and rotates the hull smoothly, feels controllable, runs on both machines. **Teaches:** physics-based movement, why you don't fight the physics engine with transform writes.

**Phase 2 — Turret Aim + Shooting + Destructible Target.** Independently-aiming turret that fires shells which destroy a dummy target. Deliverables: `TurretAim` (turret child rotates toward mouse-ray ground point), muzzle transform, `WeaponSystem` (spawn shell on click with cooldown), `Projectile` prefab + script, a destructible cube that despawns on hit. **Done:** turret tracks mouse independent of hull facing; click fires from the muzzle; shell destroys the target; cooldown works. **Teaches:** decoupled child-transform rotation; instantiating and launching projectiles. *First real "why is nothing happening" debugging.*

**Phase 3 — Health/Damage + One Enemy with Simple AI.** A health system and one enemy tank that patrols, detects, aims, fires. Deliverables: `Health` (HP, `TakeDamage`, `OnDied` event, hit flash); `Projectile` applies damage; enemy prefab reusing `TurretAim`/`WeaponSystem`; `EnemyAI` state machine. **Done:** player can destroy the enemy; enemy detects within range, aims, shoots back, can kill the player; both deaths fire events. **Teaches (the heaviest learning phase):** C# events/delegates (subscribe in `OnEnable`, unsubscribe in `OnDisable`) and a hand-rolled `enum` state machine. *No NavMesh.* **Pair-program this one.**

**Phase 4 — VERTICAL SLICE.** A genuinely playable 30–60s mission. Deliverables: `Level_01` greybox (cover, spawns, one enemy); `Persistent` scene with `GameManager`/`MissionManager`/`HUD`; "destroy all enemies" objective; win/lose panels; HUD health bar + objective text; additive scene loading. **Done:** launch → play → win on enemy death OR lose on player death → panel → restart; both members confirm it's fun-ish and bug-free on their OS. **This is the make-or-break milestone — hit it and we ship something.** **Teaches:** additive scene loading; driving UI from events.

**Phase 5 — Content: Missions + Mission System.** Two more levels and a clean, data-driven way to define missions. Deliverables: `Level_02`, `Level_03` (one each); the second objective type ("destroy the depot"); `MissionData` ScriptableObjects driving `MissionManager`; level-to-level progression. **Done:** play mission 1 → 2 → 3 with different objectives/layouts; missions are data assets, not hardcoded. **Teaches:** ScriptableObjects — a data container you create and edit in the Inspector like a config file; the one advanced concept that directly pays for itself in collaboration.

**Phase 6 — Art Pass (time-boxed).** Replace greybox with self-made low-poly art; light audio/VFX. Deliverables: low-poly tank model(s), a 3–5 item jungle prop kit, materials, optional muzzle/explosion particles, a few sounds. **Done:** levels look like a jungle, not grey boxes, while playing identically. **Hard rule:** art is time-boxed (~1.5 wk); "greybox with nice materials" is an acceptable ship state; **art never blocks gameplay** (gameplay was done in Phase 4). **Teaches:** basic Blender low-poly + Unity materials; optionally particles and `AudioSource`.

**Phase 7 — Build, Cross-Platform Test & Package.** Working builds on Windows and macOS; submission package. Deliverables: Windows build (Andreas), macOS Apple Silicon build (Viktor), short run instructions, a gameplay capture, a tagged release. **Done:** both builds launch and play start-to-finish on the target OS with no console errors; submission packaged. **Teaches:** Unity build settings; per-platform gotchas.

---

## 5. What we build first — this week (do Phase 0 + a slice of Phase 1)

1. **Day 1:** Confirm both machines run Unity `6000.0.76f1`; verify `Visible Meta Files` + `Force Text`; run `setup-unity-merge.sh`; create the folder structure **in the editor** (so `.meta` files generate). Commit.
2. **Day 1–2:** Do a trivial PR round-trip (add a `Sandbox` scene, one of us reviews + merges) to **prove the workflow and `.meta` handling actually work** before any real code. That proof is the deliverable.
3. **Day 2–4:** Build the **`TankController`** on a flat plane — a greybox tank you can drive and rotate with Rigidbody. One prefab, one script, no turret yet.
4. **Day 5:** Get a cylinder "turret" child to rotate toward the mouse (start of Phase 2). Don't add shooting yet.

If by week's end you can both clone-and-play with no errors, round-trip a reviewed PR cleanly, and **drive a greybox tank around a plane with an aiming turret**, you have a real foundation — and you've already learned Rigidbody movement + child-transform rotation.

---

## One last challenge to your assumptions

The hard part of this project is **not** the tank controller, the shooting, or even the enemy AI — you can absolutely build all of that. The hard part is **saying no**: not adding a fourth enemy type, not building a fancy menu, not starting the art before the greybox is fun, not chasing NavMesh because a tutorial made it look cool. The discipline to hit the **vertical slice (Phase 4)** before doing anything else — and to **cut the 3rd mission and shrink the art** the moment the deadline gets tight — is what actually ships this game. Build the small fun thing first; everything else is a bonus you earn by finishing.
