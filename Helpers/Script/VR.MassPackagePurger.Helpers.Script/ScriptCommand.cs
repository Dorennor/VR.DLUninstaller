/*
    Copyright (c) 2018 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): new file; the parsed ScriptHelper command line.
*/

namespace VR.MassPackagePurger.Helpers.Script
{
    /// <summary>
    /// A parsed ScriptHelper.exe command: what to do and, for uninstall, the tweak id.
    /// </summary>
    public sealed record ScriptCommand(ScriptCommandKind Kind, string? TweakId);
}
