# VR.BulkUninstaller — implementation plan

Working title. Status markers: [ ] todo, [~] in progress, [x] done.

## 0. Repository layout (decision 2026-12-15)

Own private repo `Dorennor/VR.BulkUninstaller`. BCU was first an unmodified submodule; on 2026-12-15 (user decision) its source
was bundled into `external/BCU` (base upstream commit 30da6093, see `external/BCU-UPSTREAM.md`) so core changes (scan speed)
live in our private repo.

- Core changes are ordinary commits under `external/BCU`, kept small and self-contained, so they can later go to a public
  fork `Dorennor/Bulk-Crap-Uninstaller` (Actions disabled, remote `mine`) as upstream PRs.
- Upstream updates: merge the new upstream source into `external/BCU` by hand (diff from 30da6093), build, test.
- Prefer fixes in our own code (wrappers, scanners, post-processing); touch the core only where it is the real bottleneck.
- Licensing: BCU is Apache-2.0. Ship its `Licence.txt` + `NOTICE` in the installer (`licenses\BCU\`), mention it in README and
  the About page. Our code: license chosen when the repo goes public (MIT or Apache-2.0).
- Name must not imitate BCU branding (own name, own icon).

```
VR.BulkUninstaller/
  external/BCU/                       submodule (UninstallTools, SteamHelper, StoreAppHelper, ... built from source)
  VR.BulkUninstaller/                 WPF app (net10.0-windows, WPF-UI, CommunityToolkit.Mvvm, MS DI)
  VR.BulkUninstaller.Core/            our logic, no UI: app catalogue wrapper, scanners, rules, Steam module, backups
  VR.BulkUninstaller.Tests/           NUnit
  installer/                          Inno Setup script + Build-Installer.ps1
  tools/Deploy.ps1                    build installer, install silently to D:\Programs\<App>
  CONTEXT.md  ANALYSIS.md  PLAN.md  README.md
```

Packaging constraint: BCU core finds its helper exes (SteamHelper.exe, StoreAppHelper.exe, UninstallerAutomatizer.exe,
ScriptHelper.exe, UniversalUninstaller.exe …) next to its own assembly → **folder deployment, not single-file**.
Installer installs the folder; app requires admin (BCU manifest is requireAdministrator, uninstalling needs it).

## Stage 1 — skeleton + core proof
- [x] git init, .gitignore, .editorconfig (from GamesProgressTracker), submodule at upstream HEAD (v6.3).
- [x] Solution (.slnx) with our 3 projects + referenced BCU projects (UninstallTools, KlocTools deps, helper exes).
- [x] Analyzers / code style enforced for our projects only; BCU projects keep their own Directory.Build.props.
- [x] Build helper exes into our output folder (post-build copy or ProjectReference with ReferenceOutputAssembly=false).
- [x] Minimal WPF window: load the app list through `ApplicationUninstallerFactory` with progress; show name/publisher/size/date/source.
- [~] Verify: list matches BCU's on this PC (count, Steam games, Store apps), no WinForms window appears.

## Stage 2 — MVP (replaces БЦУ for daily use)
Main window (WPF-UI FluentWindow, own solid "graphite" palette instead of Mica, light/dark/system theme + accent presets):
- [x] App list: DataGrid with virtualization; checkbox bound to `IsChecked` on the item view model (fixes problem 1);
      columns: icon, name, publisher, version, install date, size, source, startup, 64-bit; column chooser, remembered widths/order/sort.
- [x] Search box (name, publisher, path) with instant filter.
- [~] Filter panel as chips/toggles (done: sources, size chips + range slider, date chips + From/To, system/updates/protected; todo: hide Microsoft, publisher, startup, presets) (problem 5): source (Registry / MSI / Steam / Store / Chocolatey / Scoop / Windows feature/update / orphan),
      hide Microsoft, hide system components, protected, size range, install date range, publisher, has startup entry,
      "not used for N days" (later), saved filter presets.
- [ ] Grouping (none / date / publisher / source) — optional, off by default.
- [x] Details pane for the selected app (certificate still todo) (paths, uninstall strings, registry key, certificate) + "open folder / open regedit".
- [~] Uninstall flow (built, NOT tested by the user with a real uninstall): confirm dialog → queue (sequential, quiet where possible) → progress page → leftovers page.
- [~] Leftovers page (flat list grouped by app, confidence pill, reasons, preselect Good+; categories/game saves todo): tree grouped by app and category (Program / Settings / Game saves / Cache / Registry / Shortcuts / Startup / Tasks),
      confidence + "why" for each item, preselect Good+, game saves never preselected.
- [x] **Leftover search runs for every selected app whose files/registry are gone, regardless of task status** (fixes the Ixion case).
- [~] Backups before deleting (done: .reg export + Recycle Bin; todo: zip mode, history/restore): registry → .reg export, files → zip (or Recycle Bin, setting); history page with restore.
- [~] Protected paths (problem 2) (done: built-ins + user list + Vortex markers, enforced at delete; todo: UI, Steam/Epic/GOG libraries, "never suggest"): global list, never shown and never deleted; built-in presets
      (Vortex staging + AppData, MO2, Steam/Epic/GOG libraries, Ludusavi backups, OneDrive/Google Drive roots), user entries;
      enforced again at delete time. "Never suggest this" action on any leftover item.
- [~] Install date sanity (problem 7): reject future / pre-1995 dates → fall back to file times; show date source in details; sort by DateTime.
- [x] Window state (problem 8): save RestoreBounds + last non-minimized state on close; restore maximized correctly; multi-monitor safe.
- [x] User requests 2026-12-15: app icons next to names (like BCU); fully customizable table (show/hide/reorder columns,
      remembered widths/sort); search bar right above the table (browser-like, Ctrl+F); richer look beyond plain "Win11 cosplay":
      own accent colors, stat cards, colored source badges, size bars, selection action bar, subtle animations — no gimmicks.
- [x] Settings window (2026-12-16; BCU settings ported: scan sources + program folders, quiet/retry/kill stuck, click-through automatizer + daemon, concurrency + one loud, restore point Ask/Always/Never, keep awake, ignore BCU protection, simulate, before/after commands, leftover preselect/unlikely/.reg backup + folder, protected folders UI. Dropped on purpose: caches (stale data), ratings/statistics/update checks, toolbar/legend/treemap toggles. Todo: double-click action, certificate check, appearance inside the window): theme, scan sources, quiet uninstall, backup location/mode, protected paths, junk confidence default.
- [ ] App data backup + Export/Import (same pattern as Universal Backup Tool / Games Progress Tracker).
- [ ] Inno installer + Deploy.ps1; version 0.1.0.

## Stage 3 — better uninstall + leftovers (our scanners, in VR.BulkUninstaller.Core)
- [ ] **Steam module** (problem 4), replaces SteamHelper loud mode:
      1. if Steam is not running: start it; wait until ready (process up AND `HKCU\Software\Valve\Steam\ActiveProcess\ActiveUser` ≠ 0
         AND steamwebhelper alive), with timeout and status text;
      2. send `steam://uninstall/<appid>`; if the manifest is still there after N s and no Steam dialog appeared → resend once;
      3. wait for `appmanifest_<id>.acf` to disappear, with progress, timeout and Cancel;
      4. multiple Steam games → one by one, Steam started once.
- [ ] App fingerprint collected **before** uninstall: registry (name, publisher, paths), exe version info (CompanyName, ProductName,
      FileDescription), Steam appid + publisher/developer, Unity `*_Data\app.info` (company/product → exact `LocalLow\<Company>\<Product>`),
      Unreal project name (`<Project>\Binaries` → `LocalAppData\<Project>\Saved`), Squirrel/Electron (`LocalAppData\<App>\Update.exe`).
- [ ] Name normalization for matching: case, punctuation (`R.E.P.O.` → `repo`), spaces/CamelCase (`BulwarkStudios` ↔ `Bulwark Studios`);
      short names (≤4) allowed only when confirmed by a second signal (publisher parent folder, app.info, Ludusavi).
- [ ] **Ludusavi manifest** scanner: download/cached `manifest.yaml` (mtkennerly/ludusavi-manifest), refresh weekly; match by Steam id / title;
      paths go into the "Game saves / config" category.
- [ ] Empty parent cleanup: after removing `LocalLow\BulwarkStudios\Ixion`, propose `BulwarkStudios` if it becomes empty.
- [ ] Install folder left empty after the uninstaller → propose it (BCU leaves these, upstream #162).
- [ ] Extra registry/system scanners: scheduled tasks (#1047), services, firewall rules (exists), file associations, context-menu handlers.
- [ ] Orphan scan (no uninstall): folders in AppData / LocalAppData / LocalLow / ProgramData / Documents\My Games that match no installed app —
      "Leftovers of removed apps" page, all items Questionable by default.
- [ ] Leftover regression tests: fixture folder trees + fake app entries (R.E.P.O., Ixion, Discord, Blender versions, Vortex Fallout 4 case).

## Stage 4 — optional / later
- [ ] MSI component tables via Windows Installer API (exact files/keys for MSI apps).
- [ ] Install monitoring (snapshot before/after or ETW) — Revo/Total Uninstall style.
- [ ] Last-used info (UserAssist / Prefetch) → "not used for N days" filter.
- [ ] Other launchers: Epic, GOG, EA, Ubisoft, Battle.net uninstall via their own commands.
- [ ] Upstream PRs for generic core fixes.

## Conventions
- Our code: the 27 C# rules (csharp-formatting-rules memory), DI, options, tests, analyzers clean.
- Submodule code: untouched, not reformatted, excluded from our analyzers.
- UI language: English (like other apps); chat Ukrainian.
- No GitHub releases / pushes unless asked; repo visibility decided later.

## Requests 2026-12-15 (later)

- [x] Theme "Like Windows" + Windows accent by default.
- [x] Size range slider (min/max) and install date From/To filters next to the preset chips.
- [x] Localization: resource-based UI strings, English default, Ukrainian, switch in Appearance (restart to apply); the BCU core follows the app language (its progress texts came in the Windows language).
- [ ] Settings: port everything from BCU's top settings panel and extend it with more options.
- [~] Speed up the BCU core (source bundled in our private repo instead of a fork, 2026-12-15): parallel MSI component lookup, faster duplicate merge (now each entry vs each entry). Measured scan ~8 s: registry 1.9, missing info 3.0 (waits on MSI lookup ~3), merge 1.2, info for merged 1.3; Windows updates 4.8 now run in parallel. Candidates for upstream PRs.
