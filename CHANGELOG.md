# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

**How to read this:**
- Newest first. Dates are commit dates. The whole history is here; search it (`Ctrl+F`) for an error message, a file name or a feature.
- `(a3f291)` is a short SHA — `git show a3f291` to see the diff.
- Entries explain symptom + cause, not just "fixed."
- Last known-good commit: search for `✅`. The first hit from the top is the newest version or change that was checked and worked.

---

## [Unreleased]
_Changes since the last version._

---

## [v1.7.0] — 2026-12-31 — tag v1.7.0 (2b54e56) ✅ known good

### Added
- High-fidelity 14-inch US ANSI **Apple MacBook Pro 14"** (`apple_macbook_pro_14`: 24-vertex squircle keycaps, `#0B0B0D` deck, bottom-left/right lowercase modifiers, Touch ID ring, inverted-T arrows) and **Lenovo ThinkPad X1 Carbon 14"** (`lenovo_thinkpad_x1_carbon_14`: signature smile-shaped U-curved keycaps, grouped 4-key F-row, top-left alphas, `#E2231A` red TrackPoint nestled into circularly notched G/H/B corners, plus 3 functional `MouseKey` TrackPoint buttons with crimson accent stripes). `(e62ad8a)`
- Tactile keycap rendering in `KeyboardKeyDefinition.Render` and `MouseKeyDefinition.Render`: subtle `2px` drop shadow and vertical bevel gradient on unpressed solid-color keycaps, plus proper `using` disposal of GDI+ `Brush`/`Pen` objects. `(2b54e56)`

---

## [v1.6.2] — 2026-12-31 — tag v1.6.2 (b1a2609) ✅ known good

### Added
- Square & squircle variants for both Apple MacBook (`apple_macbook` squircle + `apple_macbook_square` simple square with bold font) and Lenovo ThinkPad (`lenovo_thinkpad` simple square + `lenovo_thinkpad_squircle` rounded squircle, both with big bold font and red TrackPoint), all sized for 14" laptop screens and scalable to 24"+ monitors. `(b1a2609)`

---

## [v1.6.1] — 2026-12-31 — tag v1.6.1 (e4dc482) ✅ known good

### Changed
- Lenovo ThinkPad (`keyboards/Normal/lenovo_thinkpad/`) switched to clean square keys (`679×274`) with bigger bold white legends (`Segoe UI` Bold `13pt` main keys, `9.5pt` modifiers, `7.5pt`–`8.5pt` function/nav keys) and the iconic red TrackPoint.
- Optimized Apple MacBook (`657×281`), Lenovo ThinkPad (`679×274`), Logitech MX Keys Mini (`681×279`), and `global/default.style` (`11pt` Bold) for 14" laptop screens while scaling smoothly up to 24"+ displays via diagonal mouse resize, plus automatic screen working-area fit clamping in `MainForm.ApplyWindowScale()`.

---

## [v1.6.0] — 2026-12-31 — tag v1.6.0 (c14cb4f) ✅ known good

### Added
- Aspect-ratio-locked diagonal mouse window resizing (30%–300% smooth GDI+ vector scaling via `WM_SIZING` in `MainForm`), persisted via `GlobalSettings.WindowScale`, plus right-click **Reset Window Size (100%)**. `(c14cb4f)`
- Anti-aliased rendering (`SmoothingMode.AntiAlias`, `ClearTypeGridFit`) in `MainForm.ResetBackBrushes()` and `OnPaint()` so rounded keycaps stay sharp at any zoom level. `(c14cb4f)`

### Changed
- Redesigned Apple MacBook keyboard (`keyboards/Normal/apple_macbook/`) with smooth 20-vertex rounded corners, deeper matte jet-black keycaps (`#161618`) in a `#0A0A0C` well, full-height function row with Touch ID ring, and authentic Apple font hierarchy (`Segoe UI` Regular `12.5pt` main keys, `8.25pt`–`8.5pt` lowercase modifiers). `(31f9dc5)`

---

## [v1.5.0] — 2026-12-31 — tag v1.5.0 (8297c88) ✅ known good

### Added
- Windows Installer (`installer/NohBoard.iss`, `NohBoard-by-achma-v1.5.0-Setup.exe`) with Start Menu shortcut, optional Desktop & Windows Startup shortcuts, and uninstaller alongside the Portable ZIP. `(8297c88)`
- Right-click **Check for Updates...** menu item querying `achma-learning/NohBoard-by-achma` GitHub Releases API (`VersionInfo.TryParseTag`, `MainForm.FetchLatestReleaseAsync`) with one-click browser open. `(8297c88)`

### Changed
- Architectural: `Constants.SettingsFilename` now auto-detects portable mode (`portable.txt` or `NohBoard.json` next to `NohBoard.exe`) vs. installed mode (`%AppData%\NohBoard\NohBoard.json`), preventing write failures in installed directories. `(8297c88)`
- Background startup version check now queries this repository's GitHub Releases API instead of upstream ThoNohT's legacy gist. `(8297c88)`

---

## [v1.4.1] — 2026-12-31 — tag v1.4.1 (1b0f9ee) ✅ known good

### Changed
- Default global style (`keyboards/global/default.style`) switched from blue background/gray buttons/`Courier New` to a MacBook & ThinkPad X1 Carbon-inspired dark palette (`#0E0E11` background, `#1E1F24` keys, `#F8F8FA` white text) with `Segoe UI` Bold `10.5pt`. `(1b0f9ee)`
- Updated `dark.style`, `macbook_dark.style`, `thinkpad_dark.style` (with `8.5pt` Bold overrides for narrow keys), and `mx_keys_mini_dark.style` to use `Segoe UI` Bold `10.5pt`. `(1b0f9ee)`

---

## [v1.4.0] — 2026-12-31 — tag v1.4.0 (dd051de) ✅ known good

### Added
- **Always on Top (Pin Window)** toggle in the right-click context menu (`MainForm`) and **Settings → General** (`SettingsForm`), persisted via `GlobalSettings.AlwaysOnTop`. `(a449134)`
- Minimal dark-button QWERTY keyboards (no mouse, no laptop chassis): **Apple MacBook** (`apple_macbook`), **Lenovo ThinkPad** (`lenovo_thinkpad` with red TrackPoint), **Logitech MX Keys Mini** (`logitech_mx_keys_mini`), plus global `dark.style`. `(a449134)`
- GitHub Actions release pipeline (`.github/workflows/release.yml`) building Windows `win-x64` self-contained releases and bundling original `NohBoard-ReWrite-v1.3.0.zip`. `(a449134, dd051de)`

### Changed
- First launch (no `NohBoard.json`) now defaults to **Normal → `us_intl_basic`** with `global: default` instead of opening an empty blue window. `(a449134)`
- `LoadKeyboardForm.LoadStyles()` automatically selects a keyboard's own `.style` when switching to a layout that ships with one. `(a449134)`
- Architectural: upgraded `NohBoard.csproj` from EOL `netcoreapp3.1` (`Microsoft.NET.Sdk.WindowsDesktop`) to `net8.0-windows` with `EnableWindowsTargeting` and cross-platform `NohBoard/generate_version.py`. `(a449134, dd051de)`

### Fixed
- Windows CI build failed with `The specified version string '.0' does not conform to the required format` — caused by legacy `gotri.exe` failing to expand lightweight git tags; replaced with `NohBoard/generate_version.py`. `(dd051de)`
- Error dialog on failed style load displayed an empty style name — caused by clearing `GlobalSettings.Settings.LoadedStyle` before formatting the message in `MainForm_Load`. `(a449134)`

---

## 2026-03-13 — Fork initialization (achma-learning)

### Changed
- Forked upstream `ThoNohT/NohBoard` and added GPL v2 license compliance notes and userscript brainstorm notes to `README.md`. `(5f64286)`

---

## 2020-05-11 — Upstream .NET Core 3.1 port (ThoNohT/NohBoard)

### Changed
- Architectural: ported NohBoard from .NET Framework to `.NET Core 3.1` with single-file self-contained publish tasks and VS Code debug config. `(3673f10, 8498531, f3e4b0e, f63ee1a)`

### Fixed
- Single-file published executable could not find `keyboards/` — caused by `Constants.ExePath` using assembly location instead of `Process.GetCurrentProcess().MainModule.FileName`. `(61221d9)`
- Stuck key cleanup stopped running — caused by `CheckKeys` regression introduced during hook refactor. `(b8f93c8)`

---

## 2020-04-07 — Upstream Rewrite v1.3.0 era (ThoNohT/NohBoard)

### Added
- Configurable `UpdateInterval` in `NohBoard.json`, key press hold time (`PressHold`), lock-state key capture (Caps/Num/Scroll Lock), custom window title, unsaved-change exit prompt, and Dvorak/Colemak/Workman/HaleyHalcyon/TheCore layouts. `(0cac488, 525725e, bcc0e9a, 4692913, 38301a4, 7f90f81, 0739a9d, eafcac2)`

### Fixed
- Mouse/keyboard hooks ran unnecessarily on layouts without those elements — caused by unconditionally enabling both hooks on load. `(e119c28)`
- Null reference exceptions when checking present keys or comparing null substyles — caused by missing null guards on optional key substyles. `(9cbcf3f, e2730b3)`

---

## 2013-05-20 — Original upstream project start (ThoNohT/NohBoard)
- Project started: original C++ / DirectX NohBoard keyboard visualizer (`de_nonum.kb` and legacy `.kb` layouts), later rewritten in C# WinForms + GDI+. `(ae67dba, 8181d77, 12a11f6)`

---

[Unreleased]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.7.0...HEAD
[v1.7.0]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.6.2...v1.7.0
[v1.6.2]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.6.1...v1.6.2
[v1.6.1]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.6.0...v1.6.1
[v1.6.0]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.5.0...v1.6.0
[v1.5.0]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.4.1...v1.5.0
[v1.4.1]: https://github.com/achma-learning/NohBoard-by-achma/compare/v1.4.0...v1.4.1
[v1.4.0]: https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.4.0

---

## Update Protocol (Verbatim)
> **For the AI Assistant:** When asked to "Update CHANGELOG.md":
> 1. Quick mode (default): find the most recent SHA cited in the existing file. Full rebuild (only if I ask, or there's no file): start from the first commit.
> 2. Run `git log` and `git diff --stat` for everything since that SHA.
> 3. Apply the WIP Decoder — derive intent from diffs when commit messages are vague.
> 4. Group consecutive same-intent commits into single entries; split when intent changes.
> 5. Skip noise (lockfiles, formatter passes, typos, no-op commits).
> 6. Detect version bumps in manifests — if found, move the `[Unreleased]` entries into a `## [vX.Y.Z] — YYYY-MM-DD` section and add its link reference at the bottom.
> 7. Append new entries above existing ones. **Never rewrite past entries** except to fix factual errors or repair the Keep a Changelog shape (and note the correction inline).
> 8. Keep every past section, however old. Never trim, archive or delete history.
> 9. Keep every entry under 2 lines. The file itself has no length limit.
> 10. Add ✅ markers only for tagged versions and for changes I confirmed or a check passed. For "rescue", follow Rescue Mode.
> 11. Follow [Keep a Changelog](https://keepachangelog.com/en/1.1.0/): bucket order, ISO dates, link references, `[YANKED]`, deprecations and breaking changes always listed.
