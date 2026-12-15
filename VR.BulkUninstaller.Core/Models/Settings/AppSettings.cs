using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models.Settings
{
    /// <summary>
    /// Settings.json next to the exe. Missing values get the defaults below, so older files keep working.
    /// </summary>
    public class AppSettings
    {
        public AppTheme Theme { get; set; } = AppTheme.System;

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

        public void Normalize()
        {
            this.Window ??= new();
            this.Filters ??= new();
            this.Filters.HiddenSources ??= [];
            this.ProtectedPaths ??= [];
            this.DisabledBuiltInProtectedPaths ??= [];
        }
    }
}
