using System.Windows;

using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Services
{
    public class TargetDialogService : ITargetDialogService
    {
        public IReadOnlyList<string> PickTargets()
        {
            var window = new TargetWindow();

            if (Application.Current.MainWindow is { IsVisible: true } owner)
                window.Owner = owner;

            if (window.ShowDialog() != true)
                return [];

            return window.Paths;
        }
    }
}
