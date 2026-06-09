# Daily Sync Ritual — Tanky Wars

One page. Follow it **every session** so two people on two machines never clobber each
other's work. Git is not real-time — this rhythm is how we stay in sync instead.

> **macOS:** `cd ~/TankyWars`  ·  **Windows (Git Bash):** `cd ~/TankyWars` (or your clone path)

---

## The 5 golden rules
1. **Pull before you start.** 2. **Push when you pause.** 3. **Small, frequent commits.**
4. **One owner per scene — announce in chat first.** 5. **Always commit the `.meta` with its asset.**

---

## ☀️ Before you start working (every time)
```bash
git checkout main
git pull origin main                 # get the other person's latest FIRST
git checkout -b feature/<short-name> # work on your own branch, e.g. feature/turret-aim
```
Then open Unity. Say in chat what you're starting on — **especially before touching a
shared scene** like `Persistent` ("editing Persistent now").

## 🛠️ While you work
- **Save in Unity first** (Cmd/Ctrl+S) so your changes are written to disk, then commit.
- **Commit small and often** — after each meaningful step, not all at the end:
  ```bash
  git add -A
  git commit -m "feat: turret rotates toward mouse"
  ```
- **Always commit the `.meta`** next to its asset (Unity generates these — never delete them).
- **Never commit** `Library/ Temp/ Logs/ Build/ UserSettings/` (already gitignored).
- **New binary type** (model/texture/audio)? Add it to `.gitattributes` (LFS) **before** committing it.
- **Don't edit a scene/prefab the other person is in right now.** Coordinate in chat.

## 🌙 When you're done (or taking a break)
```bash
git push -u origin feature/<short-name>
```
Then on GitHub:
1. Open a **Pull Request**.
2. The **other person reviews & merges** (never merge your own PR to `main`).
3. After it merges, clean up and start fresh next time:
   ```bash
   git checkout main
   git pull origin main
   git branch -d feature/<short-name>
   ```

## 🔁 The loop
```
pull main → branch → work + small commits → push → PR → other person reviews/merges → delete branch → repeat
```

---

## 🆘 When something goes wrong (don't panic, don't force anything)
- **`git pull` says "conflict"** → ping the other person. Scene/prefab conflicts are usually
  handled by Smart Merge (already configured); if not, the scene's **owner** re-applies the change.
- **Started work on `main` by accident** → `git stash` → `git checkout -b feature/x` → `git stash pop`.
- **Forgot to pull, now behind** → commit your work on your branch first, *then*
  `git pull origin main`. Ask before doing anything fancy.
- **Unity acting weird after a pull** → close Unity and reopen (it rebuilds `Library/`).

## ⚠️ Never
- Never `git push --force` (to `main` especially).
- Never "upload the folder" to GitHub — it overwrites history and the other person's work.
- Never commit secrets or the `Library/` folder.
- Never both edit the **same scene** at the same time.

---

## Who owns what (so you naturally avoid collisions)
- **Viktor:** `Persistent` scene, `GameManager`, `MissionManager`, `Health`, HUD, `Level_03`, macOS builds.
- **Andreas:** `TurretAim`, `WeaponSystem`, `Projectile`, `EnemyAI`, `Level_01` & `Level_02`, Windows builds.
- **Paired:** Phase 4 integration, code reviews, art props.

*Want to pair live? Use Discord voice + screen-share for Editor work, or VS Code Live Share
to co-edit C# scripts in real time. The Editor itself is still one-driver-at-a-time.*
