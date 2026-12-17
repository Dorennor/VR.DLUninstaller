/*
    Copyright (c) 2018 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's ScriptHelper Program.QueryType, public.
*/

namespace VR.MassPackagePurger.Helpers.Script
{
    /// <summary>
    /// What ScriptHelper.exe was asked to do.
    /// </summary>
    public enum ScriptCommandKind
    {
        /// <summary>
        /// No command.
        /// </summary>
        None,

        /// <summary>
        /// Turn off a tweak.
        /// </summary>
        Uninstall,

        /// <summary>
        /// List the tweaks that are on.
        /// </summary>
        List,
    }
}
