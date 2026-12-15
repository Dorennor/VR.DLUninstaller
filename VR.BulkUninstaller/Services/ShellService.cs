using System.Diagnostics;
using System.IO;

using Microsoft.Win32;

using VR.BulkUninstaller.Interfaces;

namespace VR.BulkUninstaller.Services
{
    public class ShellService : IShellService
    {
        private const string RegeditAppletKey = @"Software\Microsoft\Windows\CurrentVersion\Applets\Regedit";

        public void OpenFolder(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                return;

            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });
        }

        public void OpenRegistryKey(string keyPath)
        {
            if (string.IsNullOrWhiteSpace(keyPath))
                return;

            using (var applet = Registry.CurrentUser.CreateSubKey(RegeditAppletKey))
                applet.SetValue("LastKey", "Computer\\" + keyPath);

            Process.Start(new ProcessStartInfo("regedit.exe") { UseShellExecute = true });
        }
    }
}
