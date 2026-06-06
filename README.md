# Jungle Tank Wars

A 3D mission-based tank-combat game built in Unity for school — a jungle-set,
self-built homage to classic mission-based tank shooters. Drive a tank, aim an
independently-rotating turret, destroy enemy tanks and targets, and complete
mission objectives.

**Everything in this repo is our own work** — all code, art, levels, and systems
are made by us (school integrity). No asset-store gameplay, no copied art.

- **Repo:** https://github.com/1mp3ctz/JungleTankWars
- **Team:** Unity Ficker — Viktor ([@1mp3ctz](https://github.com/1mp3ctz), lead, macOS) & Andreas ([@Vxrfrxssxn](https://github.com/Vxrfrxssxn), Windows)
- **Unity version (LOCKED):** `6000.0.76f1` (LTS) — both members use this EXACT version.

> Project tracking lives in Linear (team **Unity Ficker**, project **Jungle Tank Wars**).

## 📖 Start here

- **Working on this repo (humans or AI agents)?** Read **[AGENTS.md](AGENTS.md)** — setup, rules,
  workflow, and where to start. (Claude Code auto-reads [CLAUDE.md](CLAUDE.md).)
- **Game vision & scope:** **[docs/GAME_DESIGN.md](docs/GAME_DESIGN.md)**.

## What we're building (MVP scope)

A small but genuinely playable tank game:

- One drivable tank: hull movement + independently-aiming turret.
- Shooting, a health/damage system, and hit feedback.
- One enemy tank with a simple hand-rolled state machine (patrol → detect → aim → fire).
- A **vertical slice**: one small greybox level, one objective, win/lose, basic HUD.
- **Content target:** vertical slice + 2 more short missions (3 levels total).
- A self-made low-poly art pass, applied only after gameplay works in greybox.
- Builds that run on both Windows and macOS (Apple Silicon).

### Non-goals (explicitly out of scope)

Multiplayer/networking, NavMesh AI (unless proven necessary), save/load, settings
menus, cutscenes/story, procedural generation, destructible terrain, realistic
tank physics, mobile/console builds, inventory/upgrades. We say no to these now so
we actually finish.

## Phase overview

Build one phase, verify it, then start the next. Vertical slice first; art last.

| Phase | Goal | Teaches | Likely owner |
|------|------|---------|--------------|
| 0 | Setup, conventions, coding standards | Git/Unity hygiene, scene plan | Viktor (Andreas verifies on Windows) |
| 1 | Tank hull movement (greybox, flat ground) | Rigidbody `MovePosition`/`MoveRotation` | Viktor |
| 2 | Turret aim + shooting + destructible target | Child-transform rotation, projectiles | Andreas |
| 3 | Health/damage + one enemy with simple AI | **C# events**, hand-rolled state machine | Viktor (Health), Andreas (AI) |
| 4 | **VERTICAL SLICE** — one fun level, one objective, win/lose, HUD | Additive scenes, event-driven UI | Paired |
| 5 | Content — 2–3 short missions + mission system | **ScriptableObjects** | Andreas (L2), Viktor (L3 + data) |
| 6 | Art pass — own low-poly jungle + tank art, audio, polish | Blender basics, materials, audio/VFX | TBD (art lead) |
| 7 | Build/test Mac + Windows, package for submission | Build settings, platform gotchas | Each on own OS |

**Realistic timeline:** ~9–13 weeks part-time. Under deadline pressure, cut in this
order: drop the 3rd mission → shrink art to "nice materials on greybox." **Never cut
the vertical slice (Phase 4).**

Full details in [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md).

## First-time setup (do this once, both of you)

You need **Git**, **Git LFS**, and **Unity 6000.0.76f1** installed.

```bash
# 1. Install Git LFS (once per machine)
#    macOS:   brew install git-lfs
#    Windows: download from https://git-lfs.com
git lfs install

# 2. Clone the repo
git clone https://github.com/1mp3ctz/JungleTankWars.git
cd JungleTankWars

# 3. Wire up Unity's Smart Merge so scene/prefab conflicts are handled properly
./setup-unity-merge.sh
```

Open the project in Unity Hub with version `6000.0.76f1` and enter Play mode to
confirm a clean build.

### Required Unity project settings (confirm these match)

Under **Edit → Project Settings → Editor**:

- **Version Control → Mode:** `Visible Meta Files`
- **Asset Serialization → Mode:** `Force Text`

These make scenes/prefabs diff- and merge-friendly.

## Daily workflow (keeps us out of merge hell)

1. `git pull origin main` **first**, always.
2. `git checkout -b feature/<short-name>`.
3. Make small, focused commits: `<type>: <description>` (feat, fix, refactor, art, docs, chore).
4. Open a PR; the **other person reviews and merges** (no self-merge to `main`).
5. Keep `main` always launch-able.

### Golden rules

- Always commit each `.meta` file **with** its asset (never one without the other).
- **Never** commit `Library/`, `Temp/`, `Build/`, `Logs/`, `UserSettings/`.
- Big binaries (models, textures, audio) go through **Git LFS** — see `.gitattributes`.
  Free GitHub includes ~1 GB LFS storage; keep textures small and audio compressed.
- **Prefab everything**; edit prefabs, not shared scenes.
- **One owner per scene at a time** — coordinate in chat before touching a shared scene.

## Repo layout

```
JungleTankWars/
├── Assets/            # all game content (scenes, scripts, art, audio, settings)
├── Packages/          # Unity package manifest + lock
├── ProjectSettings/   # Unity project settings (commit these!)
├── docs/              # design + reference docs (GAME_DESIGN.md)
├── .gitignore         # ignores Unity's generated folders
├── .gitattributes     # Git LFS + Smart Merge rules
├── setup-unity-merge.sh
├── AGENTS.md / CLAUDE.md  # contributor + AI-agent onboarding
└── README.md
```

## Repo docs

- [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md) — full game vision and scope.
- [AGENTS.md](AGENTS.md) — setup, conventions, and "where to start" for contributors and AI agents.
- [CLAUDE.md](CLAUDE.md) — guidance for AI coding agents working in this repo.

## License / integrity

School project. All assets and code are original work by the team.
