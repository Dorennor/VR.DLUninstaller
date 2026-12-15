# Bundled BCU core

`external/BCU` is the source of [Bulk Crap Uninstaller](https://github.com/BCUninstaller/Bulk-Crap-Uninstaller)
(Apache-2.0, see `external/BCU/Licence.txt` and `NOTICE`), copied from upstream commit
`30da609384c98ba6e35c6530129541ea4ff3970a` (v6.3).

It was a git submodule; it is now part of this repository so our core changes (scan speed etc.) can live here.
Every change to it is a normal commit touching `external/BCU`, so a public fork for upstream pull requests can be made
later by applying `git diff <first bundling commit>..HEAD -- external/BCU` onto that upstream commit.
