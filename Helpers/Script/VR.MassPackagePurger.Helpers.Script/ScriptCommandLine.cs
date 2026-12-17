/*
    Copyright (c) 2018 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's ScriptHelper
    Program.ProcessCommandlineArguments as a pure parser (same commands and errors).
*/

namespace VR.MassPackagePurger.Helpers.Script
{
    /// <summary>
    /// Parses ScriptHelper.exe's command line: u[ninstall] id, l[ist].
    /// </summary>
    public static class ScriptCommandLine
    {
        private const string MultipleCommands = "Multiple commands specified";

        /// <summary>
        /// The command in <paramref name="args"/>.
        /// </summary>
        /// <exception cref="FormatException">The command line is wrong; the message says why.</exception>
        public static ScriptCommand Parse(IEnumerable<string> args)
        {
            ArgumentNullException.ThrowIfNull(args);

            var kind = ScriptCommandKind.None;
            string? tweakId = null;

            foreach (var arg in args)
            {
                switch (arg.ToLowerInvariant())
                {
                    case "u":
                    case "uninstall":
                        if (kind != ScriptCommandKind.None)
                            throw new FormatException(MultipleCommands);

                        kind = ScriptCommandKind.Uninstall;
                        break;

                    case "l":
                    case "list":
                        if (kind != ScriptCommandKind.None)
                            throw new FormatException(MultipleCommands);

                        kind = ScriptCommandKind.List;
                        break;

                    default:
                        if (tweakId is not null)
                            throw new FormatException("Too many parameters");

                        tweakId = arg;
                        break;
                }
            }

            if (kind == ScriptCommandKind.None)
                throw new FormatException("No commands specified");

            if (kind == ScriptCommandKind.Uninstall && tweakId is null)
                throw new FormatException("Missing ID parameter for what to uninstall");

            return new ScriptCommand(kind, tweakId);
        }
    }
}
