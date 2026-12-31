# NohBoard by achma — AI Context File
_Last synced: 2026-12-31 @ 8297c88_

## 1. What This Is (Plain English)
- **In one sentence:** A lightweight Windows desktop app that shows a live on-screen keyboard highlighting every key you press, tuned for typists and touch typers.
- **Why it exists:** Upstream [ThoNohT/NohBoard](https://github.com/ThoNohT/NohBoard) opens to an empty blue box with no layout loaded, has no Always-on-Top pin option, no modern minimal dark laptop keyboards, and hasn't had a release since 2020. This fork fixes all of that out of the box.
- **Who uses it:** Personal use + public GitHub release for Windows typists and touch typers.
- **Vibe:** Polished personal fork of a mature open-source WinForms app.

## 2. How To Run It
- **Setup once:** Install the .NET 8 SDK (`.NET 8.0+`). On Windows CI, Inno Setup 6 (`iscc`) is also used to build the installer.
- **Run dev (Windows):** `dotnet run --project NohBoard/NohBoard/NohBoard.csproj`
- **Build / publish (Windows or Linux cross-compile):**
  - Build: `dotnet build NohBoard/NohBoard.sln -c Release`
  - Publish self-contained single-file `win-x64`: `dotnet publish NohBoard/NohBoard/NohBoard.csproj -c Release -r win-x64 --self-contained true -p:AppVersion=v1.5.0 -o publish-sc` (outputs `publish-sc/NohBoard.exe`).
  - Release: push a `v*` git tag (e.g. `git tag v1.5.0 && git push origin v1.5.0`) to trigger `.github/workflows/release.yml`, which builds the Windows Installer (`Setup.exe`), Portable ZIP, and attaches the original `NohBoard-ReWrite-v1.3.0.zip`.
- **Required env vars:** None locally. CI uses GitHub's built-in `GITHUB_TOKEN` (`.github/workflows/release.yml:65`).

## 3. Tech Stack
- **Language + runtime:** C# on .NET 8 (`net8.0-windows` for the app, `netstandard2.1` for libraries) (`NohBoard/NohBoard/NohBoard.csproj:5`, `NohBoard/Hooking/Hooking.csproj:4`).
- **Framework / key libraries:** Windows Forms + GDI+ rendering; Win32 global keyboard/mouse hooks (`NohBoard/Hooking/`); Clipper polygon clipping library (`NohBoard/clipper_library/clipper.cs`); `System.Text.Json` for GitHub release checks; Inno Setup 6 for the Windows installer (`installer/NohBoard.iss`).
- **What kind of project:** Windows desktop application (self-contained single-file `win-x64` `.exe` + JSON keyboard/style packs).
- **External services:** GitHub Releases API (`https://api.github.com/repos/achma-learning/NohBoard-by-achma/releases/latest`) for in-app update checks (`NohBoard/NohBoard/Constants.cs:73`).

## 4. Code Map (The Important Files Only)
- `NohBoard/NohBoard/Program.cs` — App entry point; wraps `MainForm` in `CrashHandler`.
- `NohBoard/NohBoard/Forms/MainForm.cs` & `MainForm.Designer.cs` — Main window, GDI+ keyboard rendering loop, right-click context menu (**Always on Top**, **Check for Updates...**, **Load Keyboard**, **Settings**, edit mode).
- `NohBoard/NohBoard/Extra/GlobalSettings.cs` — Persisted settings (`AlwaysOnTop`, default first-launch `Normal/us_intl_basic` + `global: default`, window position, capitalization).
- `NohBoard/NohBoard/Constants.cs` — Portable vs. Installed detection (`IsPortable` checks `portable.txt` or `NohBoard.json` next to `NohBoard.exe`; installed mode writes to `%AppData%\NohBoard\NohBoard.json`) and GitHub repo URLs.
- `NohBoard/NohBoard/Forms/LoadKeyboardForm.cs` — Keyboard & style picker; auto-selects a keyboard's own `.style` when switching to one (`LoadKeyboardForm.cs:352`).
- `NohBoard/NohBoard/Forms/SettingsForm.cs` & `SettingsForm.Designer.cs` — Settings dialog (includes **Always on top (Pin window)**).
- `NohBoard/NohBoard/VersionInfo.cs` — Parses GitHub release tags (`vX.Y.Z`) and compares versions.
- `NohBoard/generate_version.py` — Cross-platform version generator replacing legacy `gotri.exe` for `Version.cs` and `AssemblyInfo.cs`.
- `keyboards/global/default.style` & `dark.style` — Dark MacBook/ThinkPad-inspired default palette with `Segoe UI` Bold `10.5pt`.
- `keyboards/Normal/{apple_macbook,lenovo_thinkpad,logitech_mx_keys_mini}/` — Minimal dark QWERTY layouts (no mouse, no laptop chassis) with matching `*_dark.style` files.
- `installer/NohBoard.iss` — Inno Setup 6 Windows installer definition.
- `.github/workflows/release.yml` — Windows CI pipeline building `Setup.exe`, `Portable.zip`, and bundling upstream `NohBoard-ReWrite-v1.3.0.zip`.

## 5. Rules For Editing This Code
- Keep GPL v2 license intact (`LICENSE`); preserve existing copyright headers.
- Use standard Windows built-in fonts (`Segoe UI`) in shipped `.style` files so users never hit missing-font prompts.
- Keyboard definitions (`keyboard.json`) must use `Version: 2`, Windows virtual-key codes (`KeyCodes`), and valid polygon `Boundaries`.
- Never commit `Version.cs`, `Properties/AssemblyInfo.cs`, or built binaries in `publish-sc/` / `dist/` (already gitignored).
- Every GitHub Release must include the original `NohBoard-ReWrite-v1.3.0.zip` alongside the updated Installer and Portable ZIP (`.github/workflows/release.yml`).
- Keep `MainForm_Load` safe when offline: background update checks must silently ignore network errors.

## 6. Fragile Bits & Landmines
- **Generated version files:** `Version.cs` and both `AssemblyInfo.cs` files are generated at build time by `NohBoard/generate_version.py` from `*.template` files. `NohBoard/gotri.exe` is legacy upstream and fails on lightweight git tags in CI — do not revert `.csproj` back to `gotri.exe`.
- **`DataContractJsonSerializer` bypasses constructors:** When deserializing an existing `NohBoard.json`, C# property initializers in `GlobalSettings.cs` do **not** run; they only run on first launch when `NohBoard.json` does not exist (`GlobalSettings.cs:245`).
- **`Task.Run` vs `new Task`:** `MainForm.GetLatestVersion()` returns an already-started `Task.Run(...)`; never call `.Start()` on it.
- **Portable marker (`portable.txt`):** Do not remove `portable.txt` from the Portable ZIP packaging step, and do not add it to `installer/NohBoard.iss` — it controls whether `NohBoard.json` lives beside the `.exe` or in `%AppData%\NohBoard`.
- **Skip on cleanup passes:** `NohBoard/clipper_library/clipper.cs` (third-party geometry engine) and `NohBoard/Hooking/Interop/` (low-level Win32 P/Invoke structs).

## 7. Current State
- **Last shipped:** `v1.7.0` (`2b54e56`) — High-fidelity **MacBook Pro 14"** (`apple_macbook_pro_14`) and **ThinkPad X1 Carbon 14"** (`lenovo_thinkpad_x1_carbon_14` with smile-shaped keys, G/H/B TrackPoint notches, and 3 TrackPoint `MouseKey` buttons) plus tactile keycap shadow/bevel rendering in `KeyboardKeyDefinition` & `MouseKeyDefinition`.
- **Working on now:** Idle — ready for next request.
- **Next up:** See [`TRAJECTORY.md`](./TRAJECTORY.md).

## 8. Update Protocol (Verbatim)
> **For the AI Assistant:** When asked to "Update CONTEXT.md":
> 1. Re-run Phase 0 — check for new or changed `CLAUDE.md` / `AGENTS.md` / `GEMINI.md` / `.github/` files, merge what's new, and re-run Phase 3 so each of them still points to `CONTEXT.md`.
> 2. Re-scan the tree, manifests, and `.github/workflows/` for drift.
> 3. Read our recent conversation for new decisions, fragile bits discovered, or shifted goals.
> 4. Refresh the `_Last synced_` line with today's date and current commit SHA.
> 5. Rewrite — do not append. One clean source of truth. Preserve still-true content, revise the rest.
> 6. Keep §1 and §2 in plain English. Keep the file under ~200 lines.
