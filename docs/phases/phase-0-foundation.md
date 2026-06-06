# Phase 0 — Setup, Conventions & Greybox Sandbox

**Effort:** ~0.5–1 week · **Gate to start:** none (this is the foundation) · **Owner:** Viktor leads, Andreas verifies on Windows

## Goal
Get **both** machines building the project identically and write the conventions down **before** any feature code. A clean, shared, conflict-resistant foundation is worth more than a head start on gameplay.

## Deliverables
- **Unity confirmed:** both members on `6000.0.76f1` (LTS), exact same version (check Unity Hub).
- **Project settings verified** (Edit → Project Settings → Editor): Version Control → **Visible Meta Files**; Asset Serialization → **Force Text**.
- **Git plumbing confirmed:** `git lfs install` done on both machines; `setup-unity-merge.sh` run (Smart Merge for `.unity`/`.prefab`); `.gitignore` excludes `Library/ Temp/ Build/ Logs/ UserSettings/` and generated `*.csproj`/`*.sln`; `.gitattributes` routes binaries to LFS.
- **Folder structure created in the Unity Editor** (so `.meta` files generate): `Assets/Scripts/`, `Assets/Prefabs/`, `Assets/Scenes/`, `Assets/Materials/`, `Assets/Art/`, `Assets/Missions/`.
- **Scenes scaffolded:** `Bootstrap`, `Persistent`, and a throwaway `Sandbox` scene for experiments (so nobody prototypes in a real level scene).
- **Docs committed:** `README.md`, `docs/GAME_DESIGN.md`, `AGENTS.md`, `CLAUDE.md` reflecting this plan.
- **Coding standards agreed** (see `AGENTS.md` §11): one MonoBehaviour per file, PascalCase types/methods, `[SerializeField] private` for inspector tunables, `namespace JungleTankWars`, no magic numbers.

## Definition of done
- Both Viktor and Andreas clone, open in Unity, and **enter Play mode with zero console errors**.
- A trivial change (add the `Sandbox` scene) goes through the **full workflow**: branch → commit (with its `.meta`) → push → PR → the *other* person reviews + merges → branch deleted.
- Staging a file without its `.meta` is caught in review; no gitignored folder ever appears in `git status`.

## New concept(s) taught
Git + Unity hygiene · folder/scene naming conventions · the **additive-scene + prefab-everything** collaboration plan · `.meta`/LFS discipline. **No new C#** — this phase is pure setup, on purpose.

> **Prove the workflow before you trust it.** The deliverable isn't "a repo exists" — it's *a reviewed PR that round-tripped cleanly with correct `.meta` handling on both OSes*. If the workflow is shaky now, it will be agony in Phase 4 when two people integrate. Spend the day here so you never fight Git again.
