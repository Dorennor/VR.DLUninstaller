/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's SteamHelper Program.ProcessCommandlineArguments
    as a pure parser (same commands, switches and errors).
*/

using System.Globalization;

namespace VR.MassPackagePurger.Helpers.Steam
{
    /// <summary>
    /// Parses SteamHelper.exe's command line:
    /// u[ninstall] [/s[ilent]] AppID, i[nfo] AppID, l[ist] [/i[nfo]], steam.
    /// </summary>
    public static class SteamCommandLine
    {
        private const string MultipleCommands = "Multiple commands specified";

        /// <summary>
        /// The command in <paramref name="args"/>.
        /// </summary>
        /// <exception cref="FormatException">The command line is wrong; the message says why.</exception>
        public static SteamCommand Parse(IEnumerable<string> args)
        {
            ArgumentNullException.ThrowIfNull(args);

            var kind = SteamCommandKind.None;
            var silent = false;
            var info = false;
            var appId = 0;

            foreach (var arg in args)
            {
                switch (arg.ToLowerInvariant())
                {
                    case "u":
                    case "uninstall":
                        kind = SetKind(kind, SteamCommandKind.Uninstall);
                        break;

                    case "i":
                    case "info":
                        kind = SetKind(kind, SteamCommandKind.GetInfo);
                        break;

                    case "/i":
                    case "/info":
                        if (kind != SteamCommandKind.List)
                            throw new FormatException("/info must follow the list command");

                        info = true;
                        break;

                    case "/s":
                    case "/silent":
                        if (kind != SteamCommandKind.Uninstall)
                            throw new FormatException("/silent must follow the uninstall command");

                        silent = true;
                        break;

                    case "l":
                    case "list":
                        kind = SetKind(kind, SteamCommandKind.List);
                        break;

                    case "steam":
                        kind = SetKind(kind, SteamCommandKind.SteamDir);
                        break;

                    default:
                        if (appId != 0)
                            throw new FormatException("Multiple AppIDs specified");

                        if (!int.TryParse(arg, NumberStyles.Integer, CultureInfo.CurrentCulture, out appId))
                            throw new FormatException($"Unknown argument: {arg}");

                        break;
                }
            }

            if (kind == SteamCommandKind.None)
                throw new FormatException("No commands specified");

            if (kind != SteamCommandKind.List && kind != SteamCommandKind.SteamDir && appId == 0)
                throw new FormatException("No AppID specified");

            return new SteamCommand(kind, appId, silent, info);
        }

        private static SteamCommandKind SetKind(SteamCommandKind current, SteamCommandKind next)
        {
            if (current != SteamCommandKind.None)
                throw new FormatException(MultipleCommands);

            return next;
        }
    }
}
