using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

using VR.BcuReforged.UI.Helpers;
using VR.BcuReforged.ViewModels;
using VR.BcuReforged.ViewModels.Helpers;

namespace VR.BcuReforged.UI
{
    /// <summary>
    /// BCU "List view settings" applied to the grid: the check box column, groups by the sort column, color-blind palette.
    /// </summary>
    public partial class MainWindow
    {
        private void AttachListView()
        {
            this.AppGrid.SelectionChanged += this.OnListSelectionChanged;
            this.viewModel.PropertyChanged += this.OnListViewSettingChanged;
            this.ApplyCheckboxColumn();
            this.ApplyGrouping();
            this.themeService.SetColorBlind(this.viewModel.ColorBlindMode);
        }

        private void OnListSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.viewModel.SetSelectedRows([.. this.AppGrid.SelectedItems.OfType<AppItemViewModel>()]);
        }

        private void OnListViewSettingChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(MainViewModel.UseCheckboxes):
                    this.ApplyCheckboxColumn();
                    break;

                case nameof(MainViewModel.ShowGroups):
                    this.ApplyGrouping();
                    break;

                case nameof(MainViewModel.ColorBlindMode):
                    this.themeService.SetColorBlind(this.viewModel.ColorBlindMode);
                    break;
            }
        }

        private void ApplyCheckboxColumn()
        {
            var visibility = Visibility.Collapsed;

            if (this.viewModel.UseCheckboxes)
                visibility = Visibility.Visible;

            this.AppGrid.Columns[0].Visibility = visibility;
        }

        /// <summary>
        /// Groups follow the sort column, so this runs again after every sort change.
        /// </summary>
        private void ApplyGrouping()
        {
            var view = this.viewModel.AppsView;
            view.GroupDescriptions.Clear();

            if (!this.viewModel.ShowGroups || view.SortDescriptions.Count == 0)
                return;

            view.GroupDescriptions.Add(new AppGroupDescription(view.SortDescriptions[0].PropertyName));
        }
    }
}
