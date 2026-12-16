# VR.BulkUninstaller — context

Own bulk uninstaller on .NET WPF + WPF UI, built on the core of Bulk Crap Uninstaller (БЦУ = BCU).
Repo: private `Dorennor/VR.BulkUninstaller` (pushed). App name "Bulk Crap Uninstaller" (as the original, user decision 2026-12-16); projects/repo keep VR.BulkUninstaller.

## Current status and next steps (resume here)

2026-12-17: BCU-FEATURES.md has NO open items left (GUI parity done: column filters, uninstall progress row actions, sleep
when done, leftover copy/export, Advanced copy, setup wizard, reorder, treemap, F1 help pages, BCU-console.exe CLI,
extra columns). 165 tests pass, analyzers clean. Next: own Inno test app for real uninstall tests (the user tests),
then Steam module; then improvements beyond BCU. Unverified by me (no input injection into the elevated app):
progress-page row actions, sleep countdown, leftover menu/export, real drag-drop, treemap clicks, CLI uninstall /N with a
matching list.
DECIDED: the app stays requireAdministrator. Running unelevated was tried: BCU helpers (OculusHelper, SteamHelper,
...) need elevation and the scan hangs on an error dialog. Side effect: G HUB tilt-wheel does not reach elevated
windows (verified on Games Progress Tracker), so the list has a wide horizontal scroll bar with arrow buttons instead.

Parity checklist: BCU-FEATURES.md (work from it; user wants 1:1 BCU then more).
Done (see PLAN.md checkboxes): WPF app on the BCU core; scan speed-up (≈5.4 s); Settings window; graphite design approved by the user ("норм UI вийшов", more polish
later); icons, column chooser, persisted layout/sort; search bar above the list; filters incl. size range slider and date
From/To; details pane; uninstall wizard + leftover review (NOT yet tested by the user on a real uninstall); protected paths
with Vortex markers; English/Ukrainian localization (English default, restart to switch; BCU core follows the app language);
defaults: theme "Like Windows" + Windows accent. 69 tests pass, analyzers clean.

User rules for this project:
- No caches that can show stale data — every scan shows the real installed state (BCU InfoCache stays off).
- Everything lives in our private repo for now; public fork + upstream PRs later. Keep BCU core changes in separate
  commits touching only `external/BCU` (see external/BCU-UPSTREAM.md).
- Do not uninstall/delete anything on the user's PC while developing; the user tests real uninstalls.

Scan speed work (in progress). Measured on the user's PC (24 cores, 657 entries), `Logs\scan.log` next to the exe has
per-step `[Timing]` and per-info-adder `[Performance]` lines:
- launch → list ≈ 7.9 s (was 9–10 s). BCU scan ≈ 6.9 s: registry 1.8, info for registry entries 1.8, drives 0.3,
  merge 1.5, info for merged 1.2, startup 0.3.
- Done: Windows updates (KB) load separately and join the list later (WinUpdateHelper once took 27.6 s and blocked the
  list — looked like a hang); MSI component lookup from Installer registry data (3–3.8 s → 1.4 s, identical result on
  68 243 components; commit 9df476b); MaxThreadsPerDrive 2 → 8 (set by reflection in BcuAppCatalog).
- Done 2026-12-16: MsiInfoAdder takes component paths from the registry (commit 04ef636), parallel merge scoring (d4771d7),
  NSIS marker byte search (9c20017). Full scan output compared old vs new core: identical. BCU scan ≈ 5.4 s (was ≈ 9.9 s,
  both measured while the user played a game). Remaining: FastSizeGenerator (real folder sizes, keep), MSI lookup ≈ 1.9 s.
- Settings window done 2026-12-16 (header button "Settings"; see PLAN.md). Restore point uses Windows' 24 h rule (no
  system setting changed, unlike BCU). Click-through automatizer is ON by default (as in BCU).
- NEXT: the rest of PLAN.md stage 2/3 — Steam module is high priority (start Steam, wait for login, uninstall reliably);
  the user still has to test a real uninstall with the wizard.

Small known issues: "Оновлення Windows" is cut in the filter pane (Ukrainian); size units stay MB/GB in Ukrainian.

Working notes: strings live in VR.BulkUninstaller/Resources/Strings(.uk).resx (XAML `{helpers:Tr Key}`, code
`Loc.Get/Format`); column layout keys = attached `helpers:ColumnLayout.Key`. Screenshots for checks: PrintWindow with
SetProcessDPIAware (script was in the session scratchpad; rewrite if needed). Close only the app instance you started.

## Build & layout (stage 1 done 2026-12-15)

Plan with stages and checkboxes: PLAN.md. Root cause analysis + alternatives: ANALYSIS.md.

- `external/BCU` — bundled BCU source (was a submodule; base upstream 30da6093, v6.3; see external/BCU-UPSTREAM.md). Our
  core changes are separate commits so they can become upstream PRs later.
- `tools/Build-BCU.ps1` — builds the BCU core with Visual Studio MSBuild (UninstallTools has a COM reference that
  `dotnet build` can't resolve) into `build/bcu/win-x64`: every helper exe self-contained, one shared runtime, like upstream
  publish.bat. `tools/BCU.Override.props` is passed as CustomAfterMicrosoftCommonProps and retargets all BCU projects to
  net10.0-windows10.0.18362.0 without editing BCU project files. Run after clone and after every change under external/BCU.
- `VR.BulkUninstaller.Core` — our logic. References UninstallTools/KlocTools/ObjectListView/Interop.Scripting dlls from
  `build/bcu/win-x64` + BCU's packages (System.Management 8.0.0, TaskScheduler 2.12.2) so they land in our deps.json.
  `BcuAppCatalog` wraps `ApplicationUninstallerFactory`; `InstallDateResolver` fixes problem 7 (rejects future/pre-1995 dates
  and guessed YYYYDDMM registry values → file times).
- `VR.BulkUninstaller` — WPF + WPF-UI app, exe "Bulk Crap Uninstaller.exe", always self-contained win-x64, NOT single-file
  (BCU finds helper exes next to UninstallTools.dll). After build/publish the whole `build/bcu/win-x64` is copied next to it.
  Release manifest = requireAdministrator; Debug runs as invoker for UI work.
- `VR.BulkUninstaller.Tests` — NUnit.
- Target: .NET 10 (latest LTS), SDK 11 installed. Our root Directory.Build.props holds TFM/version; MSBuild picks BCU's own
  Directory.Build.props for its projects, so ours never leaks there.
- Verified 2026-12-15: build + analyzers clean, 20 tests pass, app lists apps incl. Steam games from the BCU core.

## Source project: BCU

- Repo: https://github.com/BCUninstaller/Bulk-Crap-Uninstaller
- License: Apache-2.0 — reuse/modify allowed; keep NOTICE + copyright (Marcin Szeniak), mark modified files.
- Stack: C#, `net8.0-windows10.0.18362.0` (source/Directory.Build.props), WinForms + ObjectListView.
- Activity: v6.3 on 2026-09-07; essentially one maintainer.
- Projects under `source/`:
  - `UninstallTools` — core (app discovery, uninstall, junk search). Deps: System.Management, TaskScheduler, Microsoft.VisualBasic.
  - Helpers: `SteamHelper`, `StoreAppHelper`, `ScriptHelper`, `WinUpdateHelper`, `OculusHelper`, `UniversalUninstaller`, `UninstallerAutomatizer`, `KlocTools`.
  - UI: `BulkCrapUninstaller` (WinForms), `ObjectListView`, `SimpleTreeMap`.
  - `BCU-console` — proves the core runs without the WinForms UI.

### How BCU finds apps (`UninstallTools/Factory`)
Registry (Uninstall keys), StoreApp, Steam, Chocolatey, Scoop, Oculus, WindowsFeature, WindowsUpdate,
Script, Directory (orphan folders in Program Files without registry entry). `PredefinedFactory` is empty.
`InfoAdders/` fill missing info: quiet uninstall strings (MSI/NSIS/Inno), install location, icons, certificates, size, 64-bit, etc.

### How BCU finds leftovers (`UninstallTools/Junk`)
No database — pure heuristics by name / publisher / paths.
- Drive: InstallLocation, UninstallerLocation, CommonDrive (Program Files, AppData, ProgramData), Prefetch, WER, SpecificUninstallerKind.
- Registry: SoftwareRegKey, UninstallerKey, COM, FirewallRule, EventLog, AppCompatFlag, UserAssist, Tracing, DebugTracing,
  HeapLeakDetection, AudioPolicyConfig, InstallerFolders, RegisteredApplications.
- Misc: Shortcuts, Startup.
- Scoring (`Junk/Confidence/ConfidenceRecords.cs`), summed → Good / Questionable / Bad:
  IsUninstallerRegistryKey +20, CompanyNameMatch +4, AllSubdirsMatched +4, ExplicitConnection +4, IsEmptyFolder +4,
  ProductNamePerfectMatch +2, FolderHasNoSubdirectories +2, FilesArePresent 0, DirectlyInsideKnownFolder -1,
  CompanyNameDidNotMatch -2, ItemNameEqualsCompanyName -2, ProductNameDodgyMatch -2, ManyFilesArePresent -2,
  UsedBySimilarNamedApp -2, QuestionableDirectoryName -3, ExecutablesArePresent -4, ProgramNameIsStillUsed -4,
  PublisherIsStillUsed -4, DirectoryStillUsed -7, IsStoreApp -10.
- Weakness: it never knows what the installer actually created, so it guesses → misses folders with unrelated names, false hits on similar names.

## Decisions / plan (proposed, not yet confirmed)

- Do NOT rewrite the core. Use BCU core (`UninstallTools` + helpers) as an **unmodified** upstream (git submodule or fork), merge upstream periodically.
- Our code in separate assemblies: WPF UI (WPF UI library) + own junk scanners (via `JunkCreatorBase`) + own rules.
- C# conventions (27 rules) apply to OUR code only; vendored upstream code is excluded from analyzers and not reformatted (keeps merges clean).
- Mandatory safety: .reg export + recycle bin/archive backup before removal; admin elevation.
- Portable-friendly, lazy-friendly flows (see user preferences).

### Phases
1. Fork/submodule, build `UninstallTools`, minimal WPF window listing apps (verify core works without WinForms; check coupling to `UninstallToolsGlobalConfig`, `Localisation.resx`).
2. MVP UI: list, search, filters, bulk uninstall (quiet where possible), leftovers window with confidence, backups.
3. Better search: MSI component tables via Windows Installer API (exact files), Store package manifests, better name matching (abbreviations, no-space names, exe paths), own local rules DB ("app X also has folders Y, Z").
4. Optional: install tracking (before/after snapshot or ETW, Revo-like).

No public leftovers DB exists to plug in (Revo's is proprietary; winget manifests have no file lists).

## Problems with BCU the user has (to fix in our tool)

Full analysis with root causes and fixes: ANALYSIS.md. Short list:

1. Checkboxes in the main list randomly don't toggle / "No uninstallers selected" (upstream #468, #781, #976; author can't reproduce, suspects .NET 5/6 regression in ObjectListView). User (Dorennor) commented on #468.
2. No full-ignore list for sensitive folders. BCU once offered a Fallout 4 folder inside Vortex's AppData → modpack damaged. Upstream #348 (exclude scan paths) open; #758 (shared Blender settings deleted).
3. Weak leftover search: looks name-only, ignores publisher/dev parent folders, deletes folder contents but leaves the empty folder.
4. Steam helper hangs forever if Steam wasn't running before uninstall.
5. Left filter panel inconvenient; wants more filters.
6. Ancient UI; wants modern design with themes.
7. Install date sorting/values broken (e.g. Discord shows 12/29/2026 on 2026-12-15).
8. Always reopens windowed regardless of how it was closed/minimized. Plus many minor QOL issues.
9. Leftover algorithm should use all metadata (publisher, developer, …). Missed: `AppData\LocalLow\semiwork\Repo` (R.E.P.O.), `AppData\LocalLow\BulwarkStudios\Ixion` (Ixion). Revo does this better but is paid-with-renewals and has worse UI.

## Code findings (BCU source, cloned 2026-12-15)

- `ConfidenceGenerators.MatchStringToProductName`: names with length <= 4 are never matched (`lowestLength <= 4 → -1`) → `Repo` can never match. Only `_` is normalized; dots/spaces/CamelCase not ("R.E.P.O." ≠ "repo").
- Company match: `Publisher.Contains(parentDirName)` → "Bulwark Studios" does not contain "BulwarkStudios". No publisher at all for Steam games (`SteamFactory` sets only DisplayName).
- `CommonDriveJunkScanner`: scans JunkSearchDirs (AppData, LocalAppData, LocalLow, ProgramData, VirtualStore, Program Files) only 3 levels deep (level 0..2). Parent company folder (e.g. `BulwarkStudios`) is never proposed after its only child is removed → empty folders remain.
- Leftovers are searched only for apps present in the list at uninstall time. App removed via Steam/elsewhere → nothing finds its AppData later (only Program Files orphans via DirectoryFactory).
- **Correction (user always uninstalls via БЦУ):** `AppUninstaller.cs` ~l.251 searches leftovers only for tasks with status Completed / Invalid / Skipped-with-regkey-gone. When the Steam helper hangs and the user cancels, the task is Failed/Canceled → leftover search is silently skipped for that game. Problems 4 and 9 are linked. Ixion would otherwise score +2 (ProductNamePerfectMatch, level 1) = Good; Repo is lost anyway (4-char rule).
- Steam requirement (user): tool must start Steam itself and then uninstall reliably — never require pre-starting Steam.
- `RegistryFactory.GetInstallDate`: parses YYYYMMDD, on failure retries YYYYDDMM with no sanity check. Discord (Squirrel) writes `InstallDate=20262912` (Squirrel bug, `yyyymmdd` with minutes) → BCU shows 2026-12-29 (future).
- `SteamHelper/SteamUninstaller.LoudUninstall`: starts `steam.exe steam://uninstall/<id>` and loops `while (File.Exists(manifest))` with no timeout. Cold-started Steam often drops the URL → infinite wait. Quiet mode kills Steam and deletes folders directly.
- `SettingTools`: saves `WindowState`; if it was Minimized at close it is ignored on restore → Normal.
- `QuestionableDirectoryNames`: install, settings, config, configuration, users, data. Known/system folders list hardcoded in `UninstallToolsGlobalConfig`.

## Alternatives checked (2026-12-15)

See ANALYSIS.md. Acceptable licensing: Uninstalr (freeware, Pro $39 one-time, lifetime updates), HiBit (free, no ads),
Geek Uninstaller free / Uninstall Tool $24.95 lifetime. Revo, Total Uninstall, Soft Organizer = perpetual use but only 1 year of updates. IObit/Advanced Uninstaller excluded (ads/bundles).
