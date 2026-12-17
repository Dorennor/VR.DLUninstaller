/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's SteamHelper Program.QueryType, public.
*/

namespace VR.MassPackagePurger.Helpers.Steam
{
    /// <summary>
    /// What SteamHelper.exe is asked to do.
    /// </summary>
    public enum SteamCommandKind
    {
        /// <summary>
        /// Nothing given yet.
        /// </summary>
        None,

        /// <summary>
        /// u[ninstall] [/s[ilent]] AppID.
        /// </summary>
        Uninstall,

        /// <summary>
        /// i[nfo] AppID.
        /// </summary>
        GetInfo,

        /// <summary>
        /// l[ist] [/i[nfo]].
        /// </summary>
        List,

        /// <summary>
        /// steam: Steam's folder.
        /// </summary>
        SteamDir,
    }
}
