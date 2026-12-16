# Bcu — the original Bulk Crap Uninstaller code

This folder holds the parts of [Bulk Crap Uninstaller](https://github.com/Klocman/Bulk-Crap-Uninstaller) (BCU) by
Marcin Szeniak that BCU Reforged is built on. Licence: Apache License 2.0 — see [Licence.txt](Licence.txt) and
[NOTICE](NOTICE); both are shipped next to the program as `BCU-Licence.txt` and `BCU-NOTICE.txt`.

Base: upstream commit `30da609384c98ba6e35c6530129541ea4ff3970a` (v6.3). The code keeps its own style: our conventions
and analyzers are switched off here (`.editorconfig`), so changes stay small and easy to send upstream one day.

## What is here

| Project | Role |
| --- | --- |
| `UninstallTools` | The core: finds installed apps, runs uninstallers, searches leftovers, startup entries, uninstall lists. |
| `KlocTools` | BCU's general helpers (registry, MSI, files, processes). |
| `HelperTools` | Shared source (logging, console output) compiled into every project. |
| `ObjectListView` | Third-party WinForms list control by Phillip Piper (GPL-3.0-or-later, see its headers), bundled by BCU; used only by the separate `UniversalUninstaller.exe`. |
| `OculusHelper`, `ScriptHelper`, `SteamHelper`, `StoreAppHelper`, `WinUpdateHelper` | Helper exes the core starts to list and remove Oculus, script-defined, Steam, Store apps and Windows updates. |
| `UninstallerAutomatizer` | Clicks through uninstaller windows ("automate uninstallers" setting). |
| `UniversalUninstaller` | Removes apps that have no uninstaller (folder-only entries). |
| `es.exe` | Everything command line 1.1.0.30 (voidtools, MIT), as shipped by BCU: fast folder sizes when the Everything service runs. |

They build with plain `dotnet build` as part of `VR.BcuReforged.slnx`; the helper exes land next to `BCU Reforged.exe`,
where UninstallTools looks for them.

## Left out (not used by BCU Reforged)

BCU's WinForms program (`BulkCrapUninstaller`), `BCU-console` (ours is `VR.BcuReforged.Cli`), `BCU-launcher`, tests,
`NBug_custom`, `NetSettingBinder`, `PortableSettingsProvider`, `SimpleTreeMap` (+ test app), the WinForms editors in
`UninstallTools/Controls` and `UninstallTools/Dialogs`, the Microsoft install/uninstall troubleshooter (.diagcab:
retired by Microsoft), the installer, docs and build scripts. They are all in the upstream repository.

## Our changes (Apache-2.0 section 4b: every changed file says so in its header)

| File | Change |
| --- | --- |
| `Directory.Build.props` | Builds inside our solution: .NET 10, self-contained win-x64, default output folders, warnings quiet. |
| `UninstallTools/UninstallTools.csproj` | No COM reference, no ObjectListView / WinForms editors, no explicit Microsoft.VisualBasic package. |
| `UninstallTools/Factory/InfoAdders/FastSizeGenerator.cs` | `Scripting.FileSystemObject` late-bound instead of a COM reference. |
| `UniversalUninstaller/UniversalUninstaller.csproj`, `TargetList.cs` | The same for its folder sizes. |
| `WinUpdateHelper/WinUpdateHelper.csproj`, `UpdateManager.cs` | Windows Update Agent API late-bound instead of the WUApiLib COM reference; same calls. |
| `KlocTools/IO/MsiTools.cs` | MSI component lookup built from the Installer registry data (faster scan). |
| `KlocTools/Tools/RegistryTools.cs` | A unique temp file for each registry export (no clash with a running BCU). |
| `UninstallTools/Factory/ApplicationUninstallerFactory.cs` | Duplicate candidates scored in parallel; timing trace. |
| `UninstallTools/Factory/InfoAdders/InfoAdderManager.cs` | Time spent in each info adder traced. |
| `UninstallTools/Factory/InfoAdders/UninstallerTypeAdder.cs` | NSIS marker found with a byte search. |
| `UninstallTools/Junk/Confidence/ConfidenceCollection.cs` | `Add(ConfidenceRecord)` made public. |
| `UninstallTools/Controls`, `UninstallTools/Dialogs` | Removed (WinForms editors of BCU's own window). |

The COM and build changes are the ones worth offering upstream first: they let the whole core build without Visual
Studio's MSBuild.
