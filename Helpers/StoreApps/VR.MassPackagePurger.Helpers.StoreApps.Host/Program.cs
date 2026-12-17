/*
    Copyright (c) 2017 Marcin Szeniak (https://github.com/Klocman/)
    Apache License Version 2.0
    Modified in 2026 by Dorennor for Mass Package Purger (a fork): only the command line now; listing and removing live
    in the VR.MassPackagePurger.Helpers.StoreApps library (same commands, output and return codes).
*/

using System;
using System.IO;

using Klocman;

using Microsoft.Win32.Interop;

using VR.MassPackagePurger.Helpers.StoreApps;

namespace StoreAppHelper
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length == 0)
                return (int)ResultWin32.ERROR_BAD_ARGUMENTS;

            HelperTools.SetupEncoding();

            if (args.Length == 1 && string.Equals(args[0], @"/query", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var reader = new StoreAppReader(new PackageCatalog(), new ShellResourceStrings());
                    foreach (var app in reader.ReadApps(LogWriter.WriteExceptionToLog))
                        Console.WriteLine(HelperTools.ObjectToConsoleOutput(app));
                    return (int)ResultWin32.ERROR_SUCCESS;
                }
                catch (IOException ex)
                {
                    LogWriter.WriteExceptionToLog(ex);
                    return (int)HelperTools.ExtractHrefCode(ex);
                }
                catch (Exception ex)
                {
                    LogWriter.WriteExceptionToLog(ex);
                    return (int)ResultWin32.ERROR_FUNCTION_FAILED;
                }
            }

            if (args.Length == 2 && string.Equals(args[0], @"/uninstall", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    new StoreAppUninstaller(new PackageCatalog(), Console.Out).Uninstall(args[1]);
                    return (int)ResultWin32.ERROR_SUCCESS;
                }
                catch (IOException ex)
                {
                    return (int)HelperTools.ExtractHrefCode(ex);
                }
                catch (Exception ex)
                {
                    LogWriter.WriteExceptionToLog(ex);
                    return (int)ResultWin32.ERROR_FUNCTION_FAILED;
                }
            }

            return (int)ResultWin32.ERROR_BAD_ARGUMENTS;
        }
    }
}
