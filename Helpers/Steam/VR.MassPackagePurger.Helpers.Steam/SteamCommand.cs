/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): the parsed switches of BCU's SteamHelper Program
    (its static fields) as a value.
*/

namespace VR.MassPackagePurger.Helpers.Steam
{
    /// <summary>
    /// A parsed SteamHelper.exe command line.
    /// </summary>
    /// <param name="Kind">The command.</param>
    /// <param name="AppId">The app (uninstall, info); 0 when not given.</param>
    /// <param name="Silent">/silent after uninstall.</param>
    /// <param name="Info">/info after list.</param>
    public sealed record SteamCommand(SteamCommandKind Kind, int AppId, bool Silent, bool Info);
}
