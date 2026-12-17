/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): the parsed arguments of BCU's WinUpdateHelper Program
    (its static fields) as a value.
*/

namespace VR.MassPackagePurger.Helpers.WindowsUpdate
{
    /// <summary>
    /// A parsed WinUpdateHelper.exe command line.
    /// </summary>
    /// <param name="Kind">The command.</param>
    /// <param name="UpdateId">The update to uninstall; null for list.</param>
    public sealed record WindowsUpdateCommand(WindowsUpdateCommandKind Kind, string? UpdateId);
}
