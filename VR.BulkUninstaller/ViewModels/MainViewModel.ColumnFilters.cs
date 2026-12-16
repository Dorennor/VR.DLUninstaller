using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Helpers;
using VR.BulkUninstaller.Interfaces;

namespace VR.BulkUninstaller.ViewModels
{
    /// <summary>
    /// Excel-style column filters of the app list (funnel in the column headers); kept in the settings like the other filters.
    /// </summary>
    public partial class MainViewModel : IColumnFilterSource
    {
        public event EventHandler? ColumnFiltersChanged;

        public ColumnFilterSet ColumnFilters { get; } = new((item, path) => AppGroupKeys.Get((AppItemViewModel)item, path));

        public IEnumerable<object> GetColumnFilterCandidates(string path)
        {
            return this.Apps.Where(app => this.MatchesBaseFilters(app) && this.ColumnFilters.Matches(app, path));
        }

        public void OnColumnFiltersChanged()
        {
            this.Settings.Filters.ColumnFilters = this.ColumnFilters.Export();
            this.RefreshView();
            this.ColumnFiltersChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
