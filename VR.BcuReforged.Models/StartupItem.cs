using UninstallTools.Startup;
using UninstallTools.Startup.Browser;
using UninstallTools.Startup.Normal;
using UninstallTools.Startup.Service;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models
{
    /// <summary>
    /// One autostart entry of the startup manager; <see cref="Refresh"/> reads it again after a change.
    /// </summary>
    public class StartupItem
    {
        public StartupItem(StartupEntryBase entry)
        {
            this.Entry = entry;
            this.Kind = GetKind(entry);
            this.Refresh();
        }

        public StartupEntryBase Entry { get; }

        public StartupKind Kind { get; }

        public string Name { get; private set; } = string.Empty;

        public string Publisher { get; private set; } = string.Empty;

        /// <summary>
        /// Short location (e.g. "Run", "Startup (all users)", task folder).
        /// </summary>
        public string Location { get; private set; } = string.Empty;

        public string LocationPath { get; private set; } = string.Empty;

        public string Command { get; private set; } = string.Empty;

        public string? CommandFilePath { get; private set; }

        public bool IsEnabled { get; private set; }

        /// <summary>
        /// Run key value or Startup folder link: these support "run for all users".
        /// </summary>
        public bool IsNormal => this.Entry is StartupEntry;

        /// <summary>
        /// A Startup folder link (can be moved to the registry).
        /// </summary>
        public bool IsLink => this.Entry is StartupEntry { IsRegKey: false };

        public bool AllUsers => this.Entry is StartupEntry { AllUsers: true };

        public System.Drawing.Icon? Icon { get; set; }

        public void Refresh()
        {
            this.Name = this.Entry.ProgramName ?? string.Empty;
            this.Publisher = this.Entry.Company ?? string.Empty;
            this.Location = this.Entry.ParentShortName ?? string.Empty;
            this.LocationPath = this.Entry.ParentLongName ?? string.Empty;
            this.Command = this.Entry.Command ?? string.Empty;
            this.CommandFilePath = this.Entry.CommandFilePath;
            this.IsEnabled = !this.Entry.Disabled;
        }

        /// <summary>
        /// BCU's one-line description: name | company | location | command.
        /// </summary>
        public override string ToString()
        {
            return this.Entry.ToLongString();
        }

        private static StartupKind GetKind(StartupEntryBase entry)
        {
            if (entry is ServiceEntry)
                return StartupKind.Service;

            if (entry is BrowserHelperEntry)
                return StartupKind.BrowserHelper;

            if (entry is StartupEntry)
                return StartupKind.Startup;

            return StartupKind.ScheduledTask;
        }
    }
}
