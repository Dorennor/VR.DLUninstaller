/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's WinUpdateHelper Program.QueryType, public.
*/

namespace VR.MassPackagePurger.Helpers.WindowsUpdate
{
    /// <summary>
    /// What WinUpdateHelper.exe is asked to do.
    /// </summary>
    public enum WindowsUpdateCommandKind
    {
        /// <summary>
        /// Nothing given yet.
        /// </summary>
        None,

        /// <summary>
        /// u[ninstall] UpdateID.
        /// </summary>
        Uninstall,

        /// <summary>
        /// l[ist].
        /// </summary>
        List,
    }
}
