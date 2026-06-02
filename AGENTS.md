# AGENTS.md — onboarding for AI coding agents (and new humans)

> If you are an AI agent (Claude Code, Codex, Cursor, Copilot, etc.) working in this repo,
> **read this file first.** It tells you what we're building, how the repo is wired, the rules
> you must follow, and where to start. Tool-agnostic on purpose.

## 1. What this project is
**Jungle Tank Wars** — a 3D tank-combat game built in **Unity** for school. It's a jungle-set,
**built-from-scratch** homage to the classic mission-based tank shooter *Desert Thunder* (that
game is *inspiration only* — we write all our own code, art, levels, and systems).

Full vision, gameplay pillars, and scope: see **[docs/GAME_DESIGN.md](docs/GAME_DESIGN.md)**.

## 2. Team
- **Viktor** (GitHub [@1mp3ctz](https://github.com/1mp3ctz)) — lead, works on **macOS (Apple Silicon)**.
- **Andreas** ([@Vxrfrxssxn](https://github.com/Vxrfrxssxn)) — works on **Windows**.
- Two people, mixed OS. Everything below assumes that.

## 3. Tech stack (do not change without team agreement)
- **Engine:** Unity **`6000.0.76f1` (LTS)** — *both machines must use this exact version.*
- **Render pipeline:** Universal Render Pipeline (URP).
- **Language:** C#.
- **Version control:** Git + **Git LFS** (binaries), hosted at
  `https://github.com/1mp3ctz/JungleTankWars` (private).
- **Target platform:** PC standalone (Windows build for submission; also runs on the Mac in-editor).
- **Project tracking:** Linear — team *Unity Ficker*, project *Jungle Tank Wars*. (Agents won't
  have Linear access; treat `docs/GAME_DESIGN.md` as the source of truth for scope.)

## 4. Repo layout
```
Assets/            # ALL game content — scenes, scripts, art, audio, settings (versioned)
Packages/          # Unity package manifest + lock (versioned)
ProjectSettings/   # Unity project settings (versioned)
docs/              # design + reference docs for humans and agents
.gitignore         # excludes Unity's generated folders (Library, Temp, Build, Logs, …)
.gitattributes     # Git LFS rules + Unity Smart Merge for scenes/prefabs
setup-unity-merge.sh   # one-time per-machine Smart Merge setup
AGENTS.md / CLAUDE.md  # this onboarding (CLAUDE.md just points here)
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
git clone https://github.com/1mp3ctz/JungleTankWars.git
cd JungleTankWars

# 3. Wire up Unity Smart Merge (run in Git Bash on Windows)
./setup-unity-merge.sh

# 4. Install Unity 6000.0.76f1 via Unity Hub, then "Add" this folder and open it.
```
Confirm in Unity once open — **Edit → Project Settings → Editor**:
- Version Control → Mode = **Visible Meta Files**
- Asset Serialization → Mode = **Force Text**

## 6. Daily workflow (follow this exactly — it prevents merge pain)
1. **`git pull`** before starting any work.
2. Create a **branch per feature**: `git checkout -b feature/<short-name>`.
3. Make changes in Unity. **Commit small and often** with clear messages.
4. **Push** and open a **Pull Request** on GitHub; the other person reviews + merges.
5. Keep PRs focused; delete the branch after merge.

### Commit message style
`type: short description` — types: `feat`, `fix`, `refactor`, `art`, `docs`, `chore`.
Example: `feat: tank hull movement with independent turret aim`.

## 7. Hard rules (agents: do not violate)
- ✅ **Always commit a `.meta` file together with its asset.** A missing `.meta` (or an orphan
  one) breaks the project for the other person. Never delete `.meta` files by hand.
- ✅ **Big binaries go through Git LFS** automatically (see `.gitattributes`: models, textures,
  audio, video, fonts). If you add a new binary type, add it to `.gitattributes` *before* committing.
- ❌ **Never edit a scene/prefab the other person is currently working on.** Unity scenes are the
  #1 merge conflict. If unsure, ask / coordinate, or split work into separate scenes/prefabs.
- ❌ **Never change the Unity version, render pipeline, or core package versions** without
  team sign-off — it can break the other machine.
- ❌ **Never `git push --force`** to `main`.
- ❌ **Never commit secrets, API keys, or personal data.**
- ⚠️ **Cross-platform hygiene:** don't create two files differing only in case (`Tank.png` vs
  `tank.png`); avoid Windows-illegal characters in names (`: ? * < > |`); keep paths short.

## 8. Where to start (current state)
Right now the repo is a **fresh URP template** (`Assets/Scenes/SampleScene.unity` + default
settings, plus the Unity tutorial readme assets). No gameplay yet.

Suggested first steps when building begins (coordinate who takes what):
1. Establish an `Assets/_Project/` folder structure: `Scripts/`, `Prefabs/`, `Scenes/`,
   `Materials/`, `Art/`, `Audio/`, `Settings/`. (Create folders in the Unity Editor so `.meta`
   files are generated.)
2. Create a clean `Game.unity` scene (leave `SampleScene` as a sandbox).
3. Build the **tank controller** first (hull drive + independent turret aim) — that's gameplay
   pillar #1 and unblocks everything else. See pillars in `docs/GAME_DESIGN.md`.
4. Keep new systems as small prefabs + focused C# components.

When in doubt about scope or priority, prefer the **MVP list** in `docs/GAME_DESIGN.md` and ask
the team before adding anything outside it.

## 9. C# / Unity conventions
- PascalCase for classes/methods/public fields-as-properties; camelCase for locals/privates;
  prefix private serialized fields conventionally (`[SerializeField] private float moveSpeed;`).
- One MonoBehaviour per file, file name == class name.
- Prefer small, single-responsibility components over giant manager classes.
- Don't hard-code magic numbers in logic — expose tunables as `[SerializeField]`.
- Put gameplay code under `Assets/_Project/Scripts/`, namespaced (e.g. `namespace JungleTankWars`).
