# NohBoard by achma

> A lightweight Windows on-screen keyboard that lights up every key you press, tuned for typists and touch typers.

**Quick start:** 1. Download the Installer or Portable ZIP from [Releases](https://github.com/achma-learning/NohBoard-by-achma/releases/latest) · 2. Run `NohBoard.exe` · 3. A dark QWERTY keyboard appears immediately — right-click to pin it on top or switch layouts.

_TODO: add a screenshot or GIF showing the dark keyboard overlay_

## What it is

This is an updated fork of [ThoNohT/NohBoard](https://github.com/ThoNohT/NohBoard) rebuilt on .NET 8 for Windows touch typers. Unlike the original release — which opens as a blank blue window with no keyboard loaded — this version launches straight into a compact dark QWERTY layout (`Normal/us_intl_basic`) with no mouse clutter. It also adds an **Always on Top** pin toggle, in-app update checks, and minimal dark keyboards modeled after an Apple MacBook, Lenovo ThinkPad (red TrackPoint included), and Logitech MX Keys Mini.

## Install & run

### Download (Windows 10/11, 64-bit — no .NET install needed)
Grab the latest release from [GitHub Releases](https://github.com/achma-learning/NohBoard-by-achma/releases/latest):
- **Installer (`NohBoard-by-achma-v*-Setup.exe`):** Standard Windows setup with Start Menu shortcut, optional Desktop / Startup shortcuts, and uninstaller. Settings save to `%AppData%\NohBoard\NohBoard.json`.
- **Portable (`NohBoard-by-achma-v*-Portable.zip`):** Unzip anywhere and run `NohBoard.exe`. Keeps `NohBoard.json` right inside the folder (controlled by `portable.txt`).
- **Original upstream (`NohBoard-ReWrite-v1.3.0.zip`):** Also bundled on every release page for reference.

### Build from source (requires .NET 8 SDK)
```bash
git clone https://github.com/achma-learning/NohBoard-by-achma.git
cd NohBoard-by-achma
dotnet run --project NohBoard/NohBoard/NohBoard.csproj
```

To build a self-contained single-file Windows `.exe`:
```bash
dotnet publish NohBoard/NohBoard/NohBoard.csproj -c Release -r win-x64 --self-contained true -o publish-sc
```

## Usage

Everything lives in the **right-click menu** anywhere on the keyboard window:
1. **Pin above other windows:** Right-click → **Always on Top (Pin Window)** (also in **Settings → General**). Your choice is remembered next time you open the app.
2. **Switch keyboard look:** Right-click → **Load Keyboard** → pick **Normal** and choose:
   - `us_intl_basic` — default compact QWERTY (dark buttons, crisp white `Segoe UI` Bold text)
   - `apple_macbook_pro_14` / `apple_macbook` / `apple_macbook_square` — MacBook Pro 14" (squircle or simple square)
   - `lenovo_thinkpad_x1_carbon_14` / `lenovo_thinkpad` / `lenovo_thinkpad_squircle` — ThinkPad X1 Carbon 14" (smile-shaped keys + TrackPoint buttons, square, or squircle)
   - `logitech_mx_keys_mini` — minimal compact Logitech MX Keys Mini layout
3. **Check for updates:** Right-click → **Check for Updates...** to check this repo's latest GitHub Release from inside the app.

## What's new

- **v1.7.0** — added high-fidelity **Apple MacBook Pro 14"** (squircle) and **Lenovo ThinkPad X1 Carbon 14"** (signature smile-shaped keys, G/H/B TrackPoint notches, and 3 TrackPoint buttons) plus tactile keycap shadow & bevel rendering. [Full changelog →](./CHANGELOG.md)

## Why I built this

Original NohBoard is great for OBS streamers, but if you just want a clean visual keyboard while practicing touch typing, it takes too many clicks every time — blank blue box on launch, no window pin, and no sleek dark laptop layouts. I forked it so it works how a typist expects on the first launch.

## License

GNU General Public License v2.0 — see [`LICENSE`](./LICENSE). Original NohBoard by Eric "ThoNohT" Bataille; fork maintained by `achma-learning`.

## See also

- [`CONTEXT.md`](./CONTEXT.md) — for AI assistants joining the project
- [`CHANGELOG.md`](./CHANGELOG.md) — what shipped when
- [`TRAJECTORY.md`](./TRAJECTORY.md) — the final goal and the to-do list
- [`RELEASE.md`](./RELEASE.md) — downloads, rollback, and how to release
