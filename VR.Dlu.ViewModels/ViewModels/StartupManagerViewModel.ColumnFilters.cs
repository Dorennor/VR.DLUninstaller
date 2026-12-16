using VR.Dlu.Models;
using VR.Dlu.ViewModels.Helpers;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.ViewModels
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
