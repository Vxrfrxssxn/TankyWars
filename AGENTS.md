# AGENTS.md — onboarding for AI coding agents (and new humans)

> If you are an AI agent (Claude Code, Codex, Cursor, Copilot, etc.) or a new human
> working in this repo, **read this file first.** It tells you what we're building,
> how the repo is wired, the rules you must follow, and where to start.

## 1. What this project is

**Tanky Wars** — a 3D mission-based tank-combat game built in **Unity** for
school. A from-scratch homage to the classic mission-based tank shooter *Desert
Thunder* (that game is *inspiration only*).

**Asset policy:** third-party **assets** (Unity Asset Store, CC0/CC-BY models, maps,
audio, VFX, etc.) **are allowed** — provided the license permits the use and **every
source is credited in [CREDITS.md](CREDITS.md)**. Prefer writing our **own gameplay
code**: this is a programming course, so the learning and the grade are in the code.
No unlicensed or uncredited copying — check each asset's license before importing,
and never commit an asset whose license forbids redistribution into a shared repo
(many paid/Asset Store items — import those per-account instead).

Full vision, gameplay, and scope: see **[docs/GAME_DESIGN.md](docs/GAME_DESIGN.md)**.

We are **beginners** (Unity Junior Programmer Pathway ~Unit 4). Favor simple,
readable code over clever abstractions. Introduce new concepts deliberately, one or
two per phase, and explain the "why."

## 2. Team

- **Viktor** ([@1mp3ctz](https://github.com/1mp3ctz)) — lead, works on **macOS (Apple Silicon)**.
- **Andreas** ([@Vxrfrxssxn](https://github.com/Vxrfrxssxn)) — works on **Windows**.
- Two people, mixed OS. Everything below assumes that.

## 3. Tech stack (do not change without team agreement)

- **Engine:** Unity **`6000.0.76f1` (LTS)** — *both machines must use this exact version.*
- **Render pipeline:** Universal Render Pipeline (URP).
- **Language:** C#.
- **Input (MVP):** old Input Manager (already known; the new Input System is out of scope for now).
- **Version control:** Git + **Git LFS** (binaries), at `https://github.com/1mp3ctz/TankyWars` (private).
- **Target platform:** PC standalone (Windows build for submission; macOS Apple Silicon also builds).
- **Project tracking:** Linear — team *Unity Ficker*, project *Tanky Wars*. (Agents won't
  have Linear access; treat `docs/GAME_DESIGN.md` as the source of truth for scope.)

## 4. Repo layout

```
Assets/            # ALL game content — scenes, scripts, art, audio, settings (versioned)
  Scripts/         # C# — one responsibility per file
  Prefabs/         # tanks, projectiles, props, markers
  Scenes/          # Bootstrap, Persistent, Level_0X
  Materials/
  Art/             # models, textures (LFS-tracked)
  Missions/        # MissionData ScriptableObject assets (Phase 5+)
Packages/          # Unity package manifest + lock (versioned)
ProjectSettings/   # Unity project settings (versioned)
docs/              # design + reference docs for humans and agents
.gitignore         # excludes Unity's generated folders (Library, Temp, Build, Logs, …)
.gitattributes     # Git LFS rules + Unity Smart Merge for scenes/prefabs
setup-unity-merge.sh   # one-time per-machine Smart Merge setup
AGENTS.md / CLAUDE.md  # this onboarding (CLAUDE.md points here)
README.md          # human quick-start
```

**Never commit** `Library/`, `Temp/`, `Obj/`, `Build(s)/`, `Logs/`, `UserSettings/`, or the
generated `*.csproj`/`*.sln`/`*.slnx` files — they're gitignored and machine-specific.

## 5. First-time setup (new machine or fresh clone)

```bash
# 1. Git LFS must be installed first (once per machine)
#    macOS:   brew install git-lfs
#    Windows: install Git for Windows (bundles Git LFS + Git Bash)
git lfs install

# 2. Clone
git clone https://github.com/1mp3ctz/TankyWars.git
cd TankyWars

# 3. Wire up Unity Smart Merge (run in Git Bash on Windows)
./setup-unity-merge.sh

# 4. Install Unity 6000.0.76f1 via Unity Hub, then "Add" this folder and open it.
```

Confirm in Unity once open — **Edit → Project Settings → Editor**:

- Version Control → Mode = **Visible Meta Files**
- Asset Serialization → Mode = **Force Text**

## 6. Daily workflow (follow this exactly — it prevents merge pain)

> 📋 **Full step-by-step ritual with troubleshooting:** [docs/DAILY_WORKFLOW.md](docs/DAILY_WORKFLOW.md)

1. **`git pull origin main`** before starting any work.
2. Create a **branch per feature**: `git checkout -b feature/<short-name>`.
3. Make changes in Unity. **Commit small and often** with clear messages.
4. **Push** and open a **Pull Request**; the **other person reviews + merges** (no self-merge to `main`).
5. Keep PRs focused; keep `main` launch-able; delete the branch after merge.

### Commit message style

`type: short description` — types: `feat`, `fix`, `refactor`, `art`, `docs`, `chore`.
Example: `feat: tank hull movement with independent turret aim`.

## 7. Scene & prefab conventions (critical for collaboration)

- **Prefab everything.** Tanks, projectiles, props, even spawn markers are prefabs.
  Editing a prefab edits one `.prefab` file, not the scene.
- **Additive scenes.** Shared systems live in `Persistent` (Viktor-owned, rarely
  changes). Gameplay lives in `Level_0X` geometry scenes.
- **One owner per scene at a time.** Announce in chat before editing a shared scene
  ("editing Persistent now"), work on a branch, PR, then release the "lock."
- **Mission config lives in ScriptableObject assets** (Phase 5+), never hardcoded in
  scenes — so missions can be authored without scene-merge conflicts.
- Unity Smart Merge is the safety net, not the plan — we *avoid* conflicts rather than merge them.

## 8. Ownership split

- **Viktor:** setup, `Persistent` scene, `GameManager`, `MissionManager`, `Health`
  + events, HUD, `Level_03`, macOS builds, packaging.
- **Andreas:** `TurretAim`, `WeaponSystem`, `Projectile`, `EnemyAI`, `Level_01` &
  `Level_02`, Windows builds.
- **Paired:** Phase 4 integration (managers + level), code reviews, art props.

## 9. Hard rules (agents: do not violate)

- ✅ **Always commit a `.meta` file together with its asset.** A missing/orphan `.meta`
  breaks the project for the other person. Never delete `.meta` files by hand.
- ✅ **Big binaries go through Git LFS** (see `.gitattributes`: models, textures,
  audio, video, fonts). New binary type? Add it to `.gitattributes` *before* committing.
  Keep textures small and audio compressed — free GitHub LFS budget is ~1 GB.
- ❌ **Never edit a scene/prefab the other person is currently working on.** Coordinate
  or split into separate scenes/prefabs.
- ❌ **Never hand-edit `.unity`/`.prefab`/`.meta` YAML** — Unity owns it; hand-edits
  corrupt files. Describe changes for a human to apply in the editor.
- ❌ **Never change the Unity version, render pipeline, input system, or core package
  versions** without team sign-off — it can break the other machine.
- ❌ **Never `git push --force`** to `main`. Never commit secrets or personal data.
- ❌ **Never add out-of-scope features** (multiplayer, NavMesh, save/load) — see
  `docs/GAME_DESIGN.md` non-goals.
- ⚠️ **Third-party assets:** only import assets whose license permits it; add every
  source to [CREDITS.md](CREDITS.md). Never commit an asset whose license forbids
  redistribution into a shared repo (most paid/Asset Store items — each teammate
  imports those via their own Unity account). Gameplay **code** should be our own.
- ⚠️ **Cross-platform hygiene:** don't create two files differing only in case
  (`Tank.png` vs `tank.png`); avoid Windows-illegal characters (`: ? * < > |`);
  never hardcode file paths (use `Path.Combine`); match asset filename casing exactly.

## 10. Where to start

Build phases in order (build → verify in-editor → next). Full phase plan in
[README.md](README.md) and [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md).

- **New to the repo?** Open the project, enter Play mode, then read
  `docs/GAME_DESIGN.md` and skim the `Assets/Scripts/` folder.
- **Building a feature?** Find its phase. Build the smallest thing that's verifiable
  in-editor, then PR. Start with **Phase 1 — tank hull movement** (it unblocks everything).
- **Adding a mission (Phase 5+)?** Create a new `MissionData` asset and a new
  `Level_0X` scene you own — don't touch existing scenes.
- **Doing art (Phase 6)?** Greybox gameplay must already work. Replace visuals only;
  don't change gameplay scripts in the same PR.

## 11. C# / Unity conventions

- One MonoBehaviour per file; file name == class name; small, single-responsibility components.
- PascalCase for classes/methods/public members; camelCase for locals/privates;
  `[SerializeField] private float moveSpeed;` for inspector-tunable privates.
- Files 200–400 lines (800 max); functions < ~50 lines; avoid nesting deeper than ~4 levels.
- Don't hard-code magic numbers — expose tunables as `[SerializeField]`.
- Movement: Rigidbody `MovePosition`/`MoveRotation` in `FixedUpdate`.
- Firing: projectile shells (Rigidbody + `OnCollisionEnter`); raycast only as documented fallback.
- Damage via direct `Health.TakeDamage(int)`; game-state signals via C# `event`
  (`OnDied`, `OnGameWon`, `OnGameLost`) — subscribe in `OnEnable`, unsubscribe in `OnDisable`.
- Enemy AI is a hand-rolled `enum`-based state machine (`switch` in `Update`). No NavMesh.
- Put gameplay code under `Assets/Scripts/`, namespaced (e.g. `namespace TankyWars`).
- No leftover `Debug.Log` spam in committed code.

## 12. Definition of done (per change)

- Builds with no console errors on the author's OS.
- The phase's in-editor verification passes (see plan in README / GAME_DESIGN).
- `.meta` files committed; no gitignored dirs committed.
- Reviewed and merged by the other person.
