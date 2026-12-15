using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models.Settings
{
    /// <summary>
    /// Settings.json next to the exe. Missing values get the defaults below, so older files keep working.
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// UI language (also used by the BCU core for its progress texts); applied at startup.
        /// </summary>
        public AppLanguage Language { get; set; } = AppLanguage.English;

        public AppTheme Theme { get; set; } = AppTheme.System;

        public AccentPreset Accent { get; set; } = AccentPreset.Windows;

        /// <summary>
        /// App list columns: visibility, width and order. Columns missing here use their defaults.
        /// </summary>
        public List<ColumnSettings> Columns { get; set; } = [];

        public string SortColumn { get; set; } = "Name";

        public bool SortDescending { get; set; }

        public WindowPlacementSettings Window { get; set; } = new();

        public FilterSettings Filters { get; set; } = new();

        public bool ShowFilterPane { get; set; } = true;

        public bool ShowDetailsPane { get; set; } = true;

        /// <summary>
        /// Folders that are never offered as leftovers and never deleted (mod managers, game saves...), on top of the built-in list.
        /// </summary>
        public List<string> ProtectedPaths { get; set; } = [];

        /// <summary>
        /// Built-in protected folders the user turned off.
        /// </summary>
        public List<string> DisabledBuiltInProtectedPaths { get; set; } = [];

        /// <summary>
        /// Use the uninstaller's quiet mode when it has one.
        /// </summary>
        public bool PreferQuietUninstall { get; set; } = true;

        /// <summary>
        /// Test mode (set by hand in Settings.json): uninstallers are not started and leftovers are not deleted, only reported.
        /// </summary>
        public bool SimulateRemoval { get; set; }

        public void Normalize()
        {
            this.Window ??= new();
            this.Filters ??= new();
            this.Filters.HiddenSources ??= [];
            this.Columns ??= [];
            this.SortColumn ??= "Name";
            this.ProtectedPaths ??= [];
            this.DisabledBuiltInProtectedPaths ??= [];
        }
    }
}
