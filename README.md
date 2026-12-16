# VR Bulk Uninstaller

An unofficial fork and modernization of [Bulk Crap Uninstaller](https://github.com/Klocman/Bulk-Crap-Uninstaller)
by Marcin Szeniak: a new WPF (Fluent) interface, English and Ukrainian, on BCU's own scanning, uninstalling and
leftover-search core. Without BCU none of this would exist — all credit for the core goes to its author and
contributors.

- Everything BCU does is reproduced 1:1 first (see [BCU-FEATURES.md](BCU-FEATURES.md)), then improved.
- Works side by side with an installed BCU: own name, own folder, own settings (`Settings.json` next to the exe),
  no file associations, no shared files. Uninstall lists (`.bcul`) are compatible both ways.
- `VRBU-console.exe` is the counterpart of `BCU-console.exe` (same verbs, switches and return codes).

## Credits and licences

- Bulk Crap Uninstaller core (`external/BCU`: UninstallTools, KlocTools and helpers) — Apache License 2.0,
  © Marcin Szeniak. Licence and NOTICE: `external/BCU/Licence.txt`, `external/BCU/NOTICE`. Our changes to it are
  listed in [external/BCU-UPSTREAM.md](external/BCU-UPSTREAM.md) and marked in each changed file.
- WPF-UI — MIT, © lepo.co. CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection — MIT, © .NET Foundation.

This is not an official BCU release; please don't report its problems to the BCU project.

## Build

`tools\Build-BCU.ps1` (BCU core, needs Visual Studio MSBuild), then `dotnet build VR.BulkUninstaller.slnx`.
