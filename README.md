# Jungle Tank Wars

A 3D tank-combat game built in **Unity** for school — a jungle-set, self-built homage to the
classic mission-based tank shooter *Desert Thunder*. All code, art, levels, and systems are our
own work.

> Project tracking lives in Linear (team **Unity Ficker**, project **Jungle Tank Wars**).

## Team
- **Viktor** ([@1mp3ctz](https://github.com/1mp3ctz)) — lead
- **Andreas** ([@Vxrfrxssxn](https://github.com/Vxrfrxssxn)) — works on Windows

## 📖 Start here
- **Working on this repo (humans or AI agents)?** Read **[AGENTS.md](AGENTS.md)** — setup, rules,
  workflow, and where to start. (Claude Code auto-reads [CLAUDE.md](CLAUDE.md).)
- **Game vision & scope:** **[docs/GAME_DESIGN.md](docs/GAME_DESIGN.md)**.

---

## First-time setup (do this once, both of you)

You need **Git**, **Git LFS**, and **Unity** installed.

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

> ⚠️ **Unity version:** agree on ONE Unity version and both use the exact same one (check it in
> Unity Hub). Mismatched versions cause noisy, avoidable diffs. Record the agreed version here:
>
> **Unity version: `6000.0.76f1` (LTS)** — both Viktor (macOS/Apple Silicon) and Andreas (Windows) must use this exact version.

### Required Unity project settings
When the Unity project is created (or first opened), confirm these under
**Edit → Project Settings → Editor**:
- **Version Control → Mode:** `Visible Meta Files`
- **Asset Serialization → Mode:** `Force Text`

These make scenes/prefabs diff- and merge-friendly. (They're the Unity default for new projects,
but always double-check.)

---

## Daily workflow (keeps us out of merge hell)

1. **Pull before you start:** `git pull`
2. **Work on a branch per feature:** `git checkout -b feature/tank-movement`
3. **Commit small and often** with clear messages.
4. **Push and open a Pull Request** on GitHub; the other person reviews + merges.
5. **Talk before touching a shared scene.** Unity scenes are the #1 thing that conflicts —
   if you both edit `Main.unity` at the same time, merging is painful. Coordinate, or split
   work into separate scenes/prefabs.

### Golden rules
- ✅ Always commit the `.meta` file **together with** its asset (never one without the other).
- ❌ Never commit `Library/`, `Temp/`, `Build/`, or `Logs/` (already gitignored).
- 🎨 Big binaries (models, textures, audio) go through **Git LFS** automatically — see
  `.gitattributes`. Heads-up: free GitHub includes 1 GB of LFS storage; if we get close we'll
  add a data pack.

---

## Repo layout
```
JungleTankWars/
├── Assets/            # all game content (created by Unity) — scenes, scripts, art, audio
├── Packages/          # Unity package manifest
├── ProjectSettings/   # Unity project settings (commit these!)
├── .gitignore         # ignores Unity's generated folders
├── .gitattributes     # Git LFS + Smart Merge rules
├── setup-unity-merge.sh
└── README.md
```
*(`Assets/`, `Packages/`, `ProjectSettings/` appear once the Unity project is created in this folder.)*
