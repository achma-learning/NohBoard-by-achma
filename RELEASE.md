# Releases

What users can download, now and before. History of every change: [`CHANGELOG.md`](./CHANGELOG.md). All releases: [GitHub Releases](https://github.com/achma-learning/NohBoard-by-achma/releases).

## Tracks
| Track | Release file(s) | Comes from | Version source | Tag prefix | Users get it from |
|---|---|---|---|---|---|
| NohBoard | `NohBoard-by-achma-vX.Y.Z-Setup.exe`, `NohBoard-by-achma-vX.Y.Z-Portable.zip`, `NohBoard-ReWrite-v1.3.0.zip` | Built by GitHub Actions (`.github/workflows/release.yml`: `dotnet publish` + Inno Setup 6) + upstream v1.3.0 zip | `NohBoard/NohBoard/NohBoard.csproj` (`AppVersion`) & git tag | `v` | GitHub Releases |

## Current versions
| Track | Version | Tag | Date | Download latest | Download exactly this version |
|---|---|---|---|---|---|
| NohBoard | v1.7.0 | `v1.7.0` | 2026-12-31 | [Latest Release](https://github.com/achma-learning/NohBoard-by-achma/releases/latest) | [Setup.exe](https://github.com/achma-learning/NohBoard-by-achma/releases/download/v1.7.0/NohBoard-by-achma-v1.7.0-Setup.exe) · [Portable.zip](https://github.com/achma-learning/NohBoard-by-achma/releases/download/v1.7.0/NohBoard-by-achma-v1.7.0-Portable.zip) · [Original v1.3.0](https://github.com/achma-learning/NohBoard-by-achma/releases/download/v1.7.0/NohBoard-ReWrite-v1.3.0.zip) |

## Roll back a user
- **Installed edition (`Setup.exe`):** Uninstall **NohBoard by achma** from Windows Settings → Apps (your settings in `%AppData%\NohBoard\NohBoard.json` are preserved), then download and run the previous version's installer or zip from [GitHub Releases](https://github.com/achma-learning/NohBoard-by-achma/releases). NohBoard does not auto-update, so it will not overwrite your rollback.
- **Portable edition (`Portable.zip`):** Unzip the older release into a folder and copy your existing `NohBoard.json` (and `portable.txt`) into it.

## Distribution channel — GitHub Releases
Users download releases manually from [GitHub Releases](https://github.com/achma-learning/NohBoard-by-achma/releases). From `v1.5.0` onward, **Right-click → Check for Updates...** queries `https://api.github.com/repos/achma-learning/NohBoard-by-achma/releases/latest` and opens the release page in the user's browser when a newer tag is available.

## How to release
🤖 **Agent mode** via GitHub Actions (`.github/workflows/release.yml`, `windows-latest`):
1. Bump `AppVersion` in `NohBoard/NohBoard/NohBoard.csproj` and `NohBoard/Hooking/Hooking.csproj`, move `CHANGELOG.md` `[Unreleased]` entries into `## [vX.Y.Z] — YYYY-MM-DD`, and commit to `master`.
2. Create and push an annotated tag: `git tag -a vX.Y.Z -m "NohBoard vX.Y.Z" && git push origin vX.Y.Z`.
3. GitHub Actions automatically builds `Setup.exe`, `Portable.zip`, downloads `NohBoard-ReWrite-v1.3.0.zip`, and publishes the GitHub Release.
4. Verify all 3 assets on the release page, mark the `CHANGELOG.md` heading `✅ known good`, and add a row to **Release history** below.

## Release checklist
- [ ] `dotnet build NohBoard/NohBoard.sln -c Release` succeeds with 0 errors
- [ ] `AppVersion` bumped in both `.csproj` files, `CHANGELOG.md` section dated
- [ ] Annotated `vX.Y.Z` tag pushed to `origin` and `.github/workflows/release.yml` succeeds
- [ ] Release verified (`Setup.exe`, `Portable.zip`, `NohBoard-ReWrite-v1.3.0.zip`), `CHANGELOG.md` marked `✅`, `RELEASE.md` updated

## Release history
Newest first.
| Date | Tag | Commit | Files | Notes |
|---|---|---|---|---|
| 2026-12-31 | [`v1.7.0`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.7.0) | `2b54e56` | `Setup.exe` (`d18794a5…`), `Portable.zip` (`bf632617…`), `ReWrite-v1.3.0.zip` | High-fidelity MacBook Pro 14" & ThinkPad X1 Carbon 14" (smile keys + TrackPoint) + tactile keycap shadow/bevel rendering |
| 2026-12-31 | [`v1.6.2`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.6.2) | `b1a2609` | `Setup.exe` (`cf6f30c8…`), `Portable.zip` (`0a0179f1…`), `ReWrite-v1.3.0.zip` | Both square & squircle variants for Apple MacBook and Lenovo ThinkPad |
| 2026-12-31 | [`v1.6.1`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.6.1) | `e4dc482` | `Setup.exe`, `Portable.zip`, `ReWrite-v1.3.0.zip` | Square ThinkPad with big bold font, 14" screen sizing & working-area fit |
| 2026-12-31 | [`v1.6.0`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.6.0) | `c14cb4f` | `Setup.exe` (`d075f2ea…`), `Portable.zip` (`b8b210ed…`), `ReWrite-v1.3.0.zip` | Diagonal mouse resize (aspect-locked, 30%–300%) & redesigned MacBook keycaps |
| 2026-12-31 | [`v1.5.0`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.5.0) | `8297c88` | `Setup.exe` (`85033dd3…`), `Portable.zip` (`ae178011…`), `ReWrite-v1.3.0.zip` | Installer + Portable modes, right-click Check for Updates |
| 2026-12-31 | [`v1.4.1`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.4.1) | `1b0f9ee` | `NohBoard-by-achma-v1.4.1.zip`, `ReWrite-v1.3.0.zip` | Optimized dark default style and `Segoe UI` Bold `10.5pt` font |
| 2026-12-31 | [`v1.4.0`](https://github.com/achma-learning/NohBoard-by-achma/releases/tag/v1.4.0) | `dd051de` | `NohBoard-by-achma-v1.4.0.zip`, `ReWrite-v1.3.0.zip` | Always on Top, default `us_intl_basic`, MacBook/ThinkPad/MX Keys Mini |

---

## Update Protocol (Verbatim)
> **For the AI Assistant:** when asked to "release", "ship" or "update RELEASE.md":
> 0. Say which mode you're in (🤖 Agent / 🧭 Manual / Mixed).
> 1. Phase 0: read RELEASE.md, CHANGELOG `[Unreleased]`, version sources, release candidates, tags, releases (Manual: ask me to paste what you can't open).
> 2. Phase 1: ask me what ships — only what RELEASE.md → Tracks doesn't answer yet.
> 3. Phase 2: which tracks changed since their last tag, and the bump for each.
> 4. Phase 3: prepare the bump, the CHANGELOG move, RELEASE.md, the files and the notes (Manual: as numbered file cards).
> 5. Phase 4: show me the plan and **stop**.
> 6. After my OK, Phase 5: ship it (Agent) or walk me through it step by step (Manual), verify, mark ✅, update RELEASE.md.
