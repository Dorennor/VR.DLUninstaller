using System.Windows;

using VR.Dlu.UI.Views;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.UI.Services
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
