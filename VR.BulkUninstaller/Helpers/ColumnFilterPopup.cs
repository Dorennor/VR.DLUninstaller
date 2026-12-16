using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.ViewModels;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Helpers
{
    /// <summary>
    /// Opens a column's value filter from the funnel button in its header and keeps the funnels lit while filters hide
    /// values. Works for any grid whose DataContext is an <see cref="IColumnFilterSource"/>.
    /// </summary>
    public static class ColumnFilterPopup
    {
        /// <summary>
        /// The header template's funnel button carries this tag.
        /// </summary>
        public const string ButtonTag = "ColumnFilter";

        public static void Attach(DataGrid grid, IColumnFilterSource source)
        {
            grid.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler((_, e) => OnClick(grid, source, e)));
            source.ColumnFiltersChanged += (_, _) => UpdateIndicators(grid, source);
            UpdateIndicators(grid, source);
        }

        private static void OnClick(DataGrid grid, IColumnFilterSource source, RoutedEventArgs e)
        {
            if (e.OriginalSource is not Button { Tag: ButtonTag } button)
                return;

            e.Handled = true;

            if (FindHeader(button)?.Column is not { } column || string.IsNullOrEmpty(column.SortMemberPath))
                return;

            var title = Convert.ToString(column.Header, System.Globalization.CultureInfo.CurrentCulture) ?? string.Empty;
            var popup = new Popup
            {
                PlacementTarget = button,
                Placement = PlacementMode.Bottom,
                StaysOpen = false,
                AllowsTransparency = true,
                Child = new ColumnFilterPanel { DataContext = new ColumnFilterViewModel(source, column.SortMemberPath, title) },
            };

            popup.IsOpen = true;
            UpdateIndicators(grid, source);
        }

        private static void UpdateIndicators(DataGrid grid, IColumnFilterSource source)
        {
            foreach (var column in grid.Columns)
            {
                if (ColumnFilter.GetIsEnabled(column))
                    ColumnFilter.SetIsActive(column, source.ColumnFilters.IsActive(column.SortMemberPath));
            }
        }

        private static DataGridColumnHeader? FindHeader(DependencyObject? element)
        {
            while (element is not null and not DataGridColumnHeader)
                element = VisualTreeHelper.GetParent(element);

            return element as DataGridColumnHeader;
        }
    }
}
