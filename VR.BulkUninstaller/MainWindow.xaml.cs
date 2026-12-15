using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

using VR.BulkUninstaller.Helpers;
using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.ViewModels;

namespace VR.BulkUninstaller
{
    public partial class MainWindow
    {
        private const double MinPaneWidth = 160;

        private readonly MainViewModel viewModel;
        private readonly IThemeService themeService;
        private bool wasMaximizedBeforeMinimize;

        public MainWindow(MainViewModel viewModel, IThemeService themeService)
        {
            this.viewModel = viewModel;
            this.themeService = themeService;
            this.DataContext = viewModel;
            this.InitializeComponent();

            var window = viewModel.Settings.Window;
            WindowPlacement.Apply(this, window);
            this.wasMaximizedBeforeMinimize = window.IsMaximized;
            this.ApplyPaneLayout();

            this.Loaded += this.OnLoaded;
            this.StateChanged += this.OnStateChanged;
            this.Closing += this.OnClosing;
            this.viewModel.PropertyChanged += this.OnViewModelPropertyChanged;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= this.OnLoaded;
            this.themeService.Apply(this, this.viewModel.Settings.Theme);
            await this.viewModel.ReloadCommand.ExecuteAsync(null);
        }

        private void OnStateChanged(object? sender, EventArgs e)
        {
            if (this.WindowState != WindowState.Minimized)
                this.wasMaximizedBeforeMinimize = this.WindowState == WindowState.Maximized;
        }

        private void OnClosing(object? sender, CancelEventArgs e)
        {
            this.StorePaneWidths();
            WindowPlacement.Capture(this, this.viewModel.Settings.Window, this.wasMaximizedBeforeMinimize);
            this.viewModel.SaveSettings();
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(MainViewModel.SelectedTheme):
                    this.themeService.Apply(this, this.viewModel.Settings.Theme);
                    break;

                case nameof(MainViewModel.ShowFilterPane):
                case nameof(MainViewModel.ShowDetailsPane):
                    this.StorePaneWidths();
                    this.ApplyPaneLayout();
                    break;
            }
        }

        /// <summary>
        /// A hidden pane gives its column (and its splitter's) back to the list; its width is kept for when it comes back.
        /// </summary>
        private void ApplyPaneLayout()
        {
            var window = this.viewModel.Settings.Window;
            SetPane(this.FilterColumn, this.FilterSplitterColumn, this.viewModel.ShowFilterPane, window.FilterPaneWidth);
            SetPane(this.DetailsColumn, this.DetailsSplitterColumn, this.viewModel.ShowDetailsPane, window.DetailsPaneWidth);
        }

        private void StorePaneWidths()
        {
            var window = this.viewModel.Settings.Window;

            if (this.FilterColumn.ActualWidth >= MinPaneWidth)
                window.FilterPaneWidth = this.FilterColumn.ActualWidth;

            if (this.DetailsColumn.ActualWidth >= MinPaneWidth)
                window.DetailsPaneWidth = this.DetailsColumn.ActualWidth;
        }

        private static void SetPane(ColumnDefinition pane, ColumnDefinition splitter, bool isVisible, double width)
        {
            if (!isVisible)
            {
                pane.MinWidth = 0;
                pane.Width = new GridLength(0);
                splitter.Width = new GridLength(0);

                return;
            }

            pane.MinWidth = MinPaneWidth;
            pane.Width = new GridLength(Math.Max(width, MinPaneWidth));
            splitter.Width = new GridLength(8);
        }
    }
}
