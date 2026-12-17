/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): BCU's WinUpdateHelper
    Program.ProcessCommandlineArguments as a pure parser (same commands and errors).
*/

namespace VR.MassPackagePurger.Helpers.WindowsUpdate
{
    /// <summary>
    /// Parses WinUpdateHelper.exe's command line: u[ninstall] UpdateID, l[ist].
    /// </summary>
    public static class WindowsUpdateCommandLine
    {
        private const string MultipleCommands = "Multiple commands specified";

        /// <summary>
        /// The command in <paramref name="args"/>.
        /// </summary>
        /// <exception cref="ArgumentException">The command line is wrong; the message says why.</exception>
        public static WindowsUpdateCommand Parse(IEnumerable<string> args)
        {
            ArgumentNullException.ThrowIfNull(args);

            var kind = WindowsUpdateCommandKind.None;
            string? updateId = null;

            foreach (var arg in args)
            {
                switch (arg.ToLowerInvariant())
                {
                    case "u":
                    case "uninstall":
                        if (kind != WindowsUpdateCommandKind.None)
                            throw new ArgumentException(MultipleCommands);

                        kind = WindowsUpdateCommandKind.Uninstall;
                        break;

                    case "l":
                    case "list":
                        if (kind != WindowsUpdateCommandKind.None)
                            throw new ArgumentException(MultipleCommands);

                        kind = WindowsUpdateCommandKind.List;
                        break;

                    default:
                        if (kind != WindowsUpdateCommandKind.Uninstall)
                            throw new ArgumentException($"Unknown argument: {arg}");

                        if (updateId is not null)
                            throw new ArgumentException("Multiple UpdateIDs specified");

                        updateId = arg;
                        break;
                }
            }

            if (kind == WindowsUpdateCommandKind.None)
                throw new ArgumentException("No commands specified");

            if (kind == WindowsUpdateCommandKind.Uninstall && updateId is null)
                throw new ArgumentException("No UpdateID specified");

            return new WindowsUpdateCommand(kind, updateId);
        }
    }
}
