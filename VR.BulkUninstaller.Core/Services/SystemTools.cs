using System.Diagnostics;

using Klocman.IO;
using Klocman.Native;
using Klocman.Tools;

using Microsoft.Win32;

using VR.BulkUninstaller.Core.Interfaces;

namespace VR.BulkUninstaller.Core.Services
{
    public class SystemTools : ISystemTools
    {
        private const string RestoreKeyPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore";
        private const string FrequencyValue = "SystemRestorePointCreationFrequency";

        public bool IsRestoreAvailable => SysRestore.SysRestoreAvailable();

        /// <summary>
        /// Windows makes at most one restore point a day unless the frequency is 0. BCU leaves it at 0 for good; here
        /// it is 0 only while the point is made, then the user's own value comes back.
        /// </summary>
        public Task<string?> CreateRestorePointAsync(string description)
        {
            return Task.Run<string?>(() =>
            {
                if (!SysRestore.SysRestoreAvailable())
                    return "System Restore is turned off";

                var previous = ReadFrequency();

                try
                {
                    var status = SysRestore.StartRestore(description, out var id, 0);

                    if (status < 0)
                        return "Windows could not create a restore point";

                    SysRestore.EndRestore(id);

                    return null;
                }
                finally
                {
                    RestoreFrequency(previous);
                }
            });
        }

        public void StartDiskCleanup()
        {
            Process.Start(new ProcessStartInfo("cleanmgr.exe") { UseShellExecute = true });
        }

        public void InstallNetFx3()
        {
            Process.Start(new ProcessStartInfo(DismTools.DismFullPath, "/Online /Enable-Feature /FeatureName:NetFx3 /All")
            {
                UseShellExecute = true,
            });
        }

        public void OpenProgramsAndFeatures()
        {
            WindowsTools.OpenControlPanelApplet(ControlPanelCanonicalNames.ProgramsAndFeatures);
        }

        public void OpenSystemRecovery()
        {
            WindowsTools.OpenControlPanelApplet(ControlPanelCanonicalNames.Recovery);
        }

        private static object? ReadFrequency()
        {
            using var key = Registry.LocalMachine.OpenSubKey(RestoreKeyPath);

            return key?.GetValue(FrequencyValue);
        }

        private static void RestoreFrequency(object? previous)
        {
            using var key = Registry.LocalMachine.OpenSubKey(RestoreKeyPath, true);

            if (key is null)
                return;

            if (previous is null)
                key.DeleteValue(FrequencyValue, false);
            else
                key.SetValue(FrequencyValue, previous, RegistryValueKind.DWord);
        }
    }
}
