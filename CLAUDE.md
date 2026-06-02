# CLAUDE.md

This is a Unity (URP, C#) game project — **Jungle Tank Wars**.

The full, tool-agnostic onboarding lives in **AGENTS.md** — read it before doing anything:

@AGENTS.md

## Quick reminders for Claude Code specifically
- This is a **two-person, mixed-OS (macOS + Windows)** project synced via **Git + Git LFS**.
- **Unity version is locked at `6000.0.76f1` (LTS)** — do not change it.
- Always commit `.meta` files alongside their assets; never touch the gitignored Unity folders
  (`Library/`, `Temp/`, `Build/`, `Logs/`, `UserSettings/`).
- New binary asset types must be added to `.gitattributes` (LFS) before committing.
- Game vision + scope: **docs/GAME_DESIGN.md**. Prefer the MVP scope; ask before exceeding it.
- Don't `git push --force`; use feature branches + PRs.
