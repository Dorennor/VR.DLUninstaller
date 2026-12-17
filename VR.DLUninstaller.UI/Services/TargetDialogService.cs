using System.Windows;

using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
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