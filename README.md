# BCU Reforged

A personal rework of [Bulk Crap Uninstaller](https://github.com/Klocman/Bulk-Crap-Uninstaller) (BCU) by Marcin Szeniak:
a new WPF interface (Fluent style, English and Ukrainian) on BCU's own scanning, uninstalling and leftover-search core.
Without BCU none of this would exist — all credit for the core goes to its author and contributors.

> **Status: test rework for personal use.** It is not an official BCU release and not a finished product. Real
> uninstalls are still being tested. If it turns out well, the plan is a proper fork of BCU and pull requests to the
> original project; until then please don't report problems with BCU Reforged to the BCU project.

## What it does

- Everything BCU 6.3 does, reproduced first (checklist: [Documentation/BCU_Features.md](Documentation/BCU_Features.md)):
  bulk and quiet uninstall, leftover search, uninstall lists (`.bcul`, compatible both ways), startup manager,
  orphaned folders, target uninstall, exports, the console app — then our own improvements.
- Runs side by side with an installed BCU: own name, own folder, own settings (`Settings.json` next to the exe), no file
  associations, nothing shared.
- `BCUR-console.exe` is the counterpart of `BCU-console.exe` (same verbs, switches and return codes).

## Solution layout

| Project | Contents |
| --- | --- |
| `VR.BcuReforged.Models` | Data shapes: installed apps, leftovers, settings, uninstall lists, search. |
| `VR.BcuReforged.Interfaces` | Service interfaces. |
| `VR.BcuReforged.Services` | Services on the BCU core (catalogue, uninstall runner, leftovers, startup, settings store) and their helpers. |
| `VR.BcuReforged.ViewModels` | View models, presentation models, UI service interfaces and the UI strings (`Resources/Strings*.resx`). |
| `VR.BcuReforged.UI` | WPF app `BCU Reforged.exe`: windows, controls, WPF services, help pages, icon. |
| `VR.BcuReforged.Cli` | `BCUR-console.exe`. |
| `VR.BcuReforged.Tests` | NUnit tests. |
| `Bcu/` | The original BCU projects we use (core + helper exes), with its licence; see [Bcu/README.md](Bcu/README.md). |
| `Documentation/` | Project context, BCU feature checklist, plan, analysis. |
| `tools/IconGen` | Renders the app icon. |

## Build

```
dotnet build VR.BcuReforged.slnx
dotnet test VR.BcuReforged.Tests
```

.NET 10 SDK on Windows; nothing else (the BCU core builds with plain `dotnet build`). The app asks for administrator
rights at start, like BCU. Output: `VR.BcuReforged.UI\bin\<configuration>\net10.0-windows10.0.18362.0\win-x64\`.

## Credits and licences

- **Bulk Crap Uninstaller** (`Bcu/`) — Apache License 2.0, © Marcin Szeniak. Licence and NOTICE: `Bcu/Licence.txt`,
  `Bcu/NOTICE`, shipped as `BCU-Licence.txt` / `BCU-NOTICE.txt`. Changed files are listed in
  [Bcu/README.md](Bcu/README.md) and marked in their headers.
- **ObjectListView** (bundled by BCU, used only by its `UniversalUninstaller.exe` helper) — GPL-3.0-or-later, © Phillip Piper.
- **es.exe** (Everything command line, bundled by BCU) — MIT, © voidtools.
- **WPF-UI** — MIT, © lepo.co. **CommunityToolkit.Mvvm**, **Microsoft.Extensions.DependencyInjection** — MIT, © .NET Foundation.

See also [NOTICE](NOTICE).
