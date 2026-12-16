using VR.BulkUninstaller.Core.Models;
using VR.BulkUninstaller.Helpers;
using VR.BulkUninstaller.Interfaces;

namespace VR.BulkUninstaller.ViewModels
{
    /// <summary>
    /// Excel-style column filters of the startup list (publisher, type, location); for this window only.
    /// </summary>
    public partial class StartupManagerViewModel : IColumnFilterSource
    {
        public event EventHandler? ColumnFiltersChanged;

        public ColumnFilterSet ColumnFilters { get; } = new(AppGroupKeys.GetText);

        public IEnumerable<object> GetColumnFilterCandidates(string path)
        {
            return this.Items.Where(item => this.MatchesBaseFilters(item) && this.ColumnFilters.Matches(item, path));
        }

        public void OnColumnFiltersChanged()
        {
            this.UpdateCount();
            this.ColumnFiltersChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
