using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

using VR.DLUninstaller.Models.Settings;

namespace VR.DLUninstaller.UI.Helpers
{
    /// <summary>
    /// Saves and restores the app list columns (visibility, width, order) by header text, and builds the column chooser menu.
    /// The header-less checkbox column is fixed and never listed.
    /// </summary>
    public static class ColumnLayout
    {
        /// <summary>
        /// Stable column id for the saved layout (headers are translated, so they can't be the key).
        /// </summary>
        public static readonly DependencyProperty KeyProperty =
            DependencyProperty.RegisterAttached("Key", typeof(string), typeof(ColumnLayout), new PropertyMetadata(null));

        private static readonly HashSet<string> HiddenByDefault =
        [
            "InstallFolder", "UninstallCommand", "RegistryKey", "QuietCommand", "UninstallerKind", "Architecture", "Startup",
            "Certificate", "Integrity", "SystemComponent", "Protected", "ProductCode", "AboutUrl", "InstallSource",
            "UninstallerLocation", "ModifyCommand", "Comment", "Note", "DisplayIcon", "DateSource",
        ];

        private static readonly HashSet<string> AlwaysVisible = ["Name"];

        /// <summary>
        /// The width each column is meant to have (saved, else XAML): what a squashed column gets back.
        /// </summary>
        private static readonly ConditionalWeakTable<DataGridColumn, object> DefaultWidths = [];

        /// <summary>
        /// Narrower than any width a visible column is meant to have: such a column was squashed by the grid (it can lay
        /// out once at almost no width while the window opens and then not give the width back).
        /// </summary>
        private const double SquashedWidth = 40;

        public static string? GetKey(DependencyObject column)
        {
            return (string?)column.GetValue(KeyProperty);
        }

        public static void SetKey(DependencyObject column, string? value)
        {
            column.SetValue(KeyProperty, value);
        }

        public static void Apply(DataGrid grid, IReadOnlyList<ColumnSettings> saved)
        {
            var byKey = saved.Where(s => !string.IsNullOrEmpty(s.Key)).GroupBy(s => s.Key).ToDictionary(g => g.Key, g => g.First());
            var columns = grid.Columns.ToList();

            foreach (var column in columns)
            {
                var key = GetKey(column);

                if (key is null)
                    continue;

                var isVisible = !HiddenByDefault.Contains(key);

                if (byKey.TryGetValue(key, out var settings))
                {
                    isVisible = settings.IsVisible || AlwaysVisible.Contains(key);

                    if (settings.Width is > 20)
                        column.Width = new DataGridLength(settings.Width.Value);
                }

                DefaultWidths.AddOrUpdate(column, column.Width);

                column.Visibility = ToVisibility(isVisible);
            }

            // Saved order first (fixed columns keep their place at the start), unknown columns after in XAML order.
            var ordered = columns
                .Select((column, index) => (column, index))
                .OrderBy(pair => GetOrderKey(pair.column, pair.index, byKey))
                .Select(pair => pair.column)
                .ToList();

            for (var index = 0; index < ordered.Count; index++)
                ordered[index].DisplayIndex = index;
        }

        public static List<ColumnSettings> Capture(DataGrid grid)
        {
            var result = new List<ColumnSettings>();

            foreach (var column in grid.Columns)
            {
                var key = GetKey(column);

                if (key is null)
                    continue;

                result.Add(new()
                {
                    Key = key,
                    IsVisible = column.Visibility == Visibility.Visible,
                    Width = CapturedWidth(column),
                    DisplayIndex = column.DisplayIndex,
                });
            }

            return result;
        }

        /// <summary>
        /// Gives squashed visible columns their intended width back once the grid has room (see <see cref="SquashedWidth"/>).
        /// </summary>
        public static void RestoreSquashed(DataGrid grid)
        {
            if (grid.ActualWidth < 400)
                return;

            foreach (var column in grid.Columns)
            {
                if (GetKey(column) is null || column.Visibility != Visibility.Visible || column.ActualWidth >= SquashedWidth)
                    continue;

                if (!DefaultWidths.TryGetValue(column, out var boxed) || boxed is not DataGridLength width)
                    continue;

                // The same value again would be no change: go through Auto so the grid measures the column anew.
                column.Width = DataGridLength.Auto;
                column.Width = width;
            }
        }

        public static ContextMenu CreateChooserMenu(DataGrid grid)
        {
            var menu = new ContextMenu();

            foreach (var column in grid.Columns.OrderBy(c => c.DisplayIndex))
            {
                var key = GetKey(column);

                if (key is null)
                    continue;

                var item = new MenuItem
                {
                    Header = column.Header,
                    IsCheckable = true,
                    IsChecked = column.Visibility == Visibility.Visible,
                    IsEnabled = !AlwaysVisible.Contains(key),
                    StaysOpenOnClick = true,
                };

                var target = column;
                item.Click += (_, _) => target.Visibility = ToVisibility(item.IsChecked);
                menu.Items.Add(item);
            }

            return menu;
        }

        /// <summary>
        /// A squashed width is not saved: the column gets its XAML width next time.
        /// </summary>
        private static double? CapturedWidth(DataGridColumn column)
        {
            if (column.ActualWidth < SquashedWidth)
                return null;

            return column.ActualWidth;
        }

        private static (int Group, int Index) GetOrderKey(DataGridColumn column, int xamlIndex, Dictionary<string, ColumnSettings> byKey)
        {
            var key = GetKey(column);

            if (key is null)
                return (0, xamlIndex);

            if (byKey.TryGetValue(key, out var settings) && settings.DisplayIndex is { } displayIndex)
                return (1, displayIndex);

            return (2, xamlIndex);
        }

        private static Visibility ToVisibility(bool isVisible)
        {
            if (isVisible)
                return Visibility.Visible;

            return Visibility.Collapsed;
        }
    }
}