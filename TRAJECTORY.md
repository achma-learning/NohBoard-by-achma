# TRAJECTORY
_Last synced: 2026-12-31 @ 8297c88 · built from: my requests (chat) + TODO comments_
_Issues skipped this run (GitHub issues are disabled on `achma-learning/NohBoard-by-achma`)._

## 🎯 Final Goal
A clean, ready-to-use Windows visual keyboard built on NohBoard specifically for typists and touch typers: opens straight into a minimal dark QWERTY layout with no mouse, stays pinned on top when toggled from the right-click menu, offers minimal MacBook, ThinkPad, and Logitech MX Keys Mini keyboards, ships as both an Installer and a Portable ZIP (always paired with the original v1.3.0 release), and checks this repository for updates from inside the app.

**Done when:**
- [x] First launch opens directly into a dark-themed, readable QWERTY keyboard without mouse (`Normal/us_intl_basic`).
- [x] Right-click menu supports **Always on Top (Pin Window)** and **Check for Updates...** against this repo.
- [x] Minimal dark MacBook, Lenovo ThinkPad, and Logitech MX Keys Mini keyboards are bundled and auto-styled.
- [x] GitHub Releases ship both Windows Installer (`Setup.exe`) and Portable ZIP alongside `NohBoard-ReWrite-v1.3.0.zip`.
- [ ] Repo documentation (`CONTEXT.md`, `CHANGELOG.md`, `TRAJECTORY.md`, `README.md`, `RELEASE.md`) and a visual screenshot are committed.

## ✅ To Do

### Now
_None right now._

### Next
- [ ] **T009** — Add a real Windows screenshot or GIF of the dark keyboard overlay to `README.md` — so visitors immediately see what the app looks like · `(chat)`

### Later
- [ ] **T010** — Replace placeholder `PressHold` tooltip in `SettingsForm` — currently displays `"TODO: Tooltip about holding presses."` · start when: next Settings UI pass · `(TODO NohBoard/NohBoard/Forms/SettingsForm.cs:146)`
- [ ] **T011** — Recalculate key text position proportionally when key boundaries change — preserves manual text offsets during edits · start when: next editor pass · `(TODO NohBoard/NohBoard/Keyboard/ElementDefinitions/KeyDefinition.cs:101)`

## ✔️ Done (latest 10)
- [x] **T008** — Complete repo documentation suite (`CONTEXT.md`, `CHANGELOG.md`, `TRAJECTORY.md`, `README.md`, `RELEASE.md`) · `(chat)`
- [x] **T007** — Add right-click **Check for Updates...** checking this repo's GitHub Releases · `(8297c88, chat)`
- [x] **T006** — Make app both Installable (`Setup.exe` with `%AppData%` config) and Portable (`Portable.zip` with `portable.txt`) · `(8297c88, chat)`
- [x] **T005** — Optimize default style with dark background/buttons, white text, and `Segoe UI` Bold `10.5pt` · `(1b0f9ee, chat)`
- [x] **T004** — Always attach original `NohBoard-ReWrite-v1.3.0.zip` alongside updated release via GitHub Actions · `(a449134, dd051de, chat)`
- [x] **T003** — Add minimal dark Apple MacBook, Lenovo ThinkPad (with red TrackPoint), and Logitech MX Keys Mini keyboards · `(a449134, chat)`
- [x] **T002** — Default first launch to `Normal/us_intl_basic` (compact QWERTY without mouse) · `(a449134, chat)`
- [x] **T001** — Add **Always on Top (Pin Window)** option in right-click menu and Settings, persisted across restarts · `(a449134, chat)`

## ❌ Won't Do
_None yet._

## ❓ Questions for me
- The previous `README.md` (`5f64286`) had brainstorm notes at the top about two browser userscript variants (a 10FastFingers visual keyboard and a universal WPM HUD keyboard). Do you want those tracked as future items in this repo, or moved to a separate userscript repo?

---

## Update Protocol (Verbatim)
> **For the AI Assistant:** when asked to "Update TRAJECTORY.md":
> 1. Re-run Phase 0: the existing file, this conversation, all GitHub issues, CHANGELOG, git log since the last sync, TODO comments.
> 2. New requests or issues → new items with the next free ID (`T` + number). IDs never change and are never reused.
> 3. Finished items → tick them and move them to **Done** with the commit or PR. Keep only the latest 10 there; older ones are already in CHANGELOG.
> 4. An issue closed as not planned, or an item I rejected → move it to **Won't Do** with the reason.
> 5. Re-order **Next** by value to me ÷ effort, and say in one line what moved and why.
> 6. Rewrite the **Final Goal** only if my requests changed the direction. Then say what changed.
> 7. Refresh the `_Last synced_` line.
