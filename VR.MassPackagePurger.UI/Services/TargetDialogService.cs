using System.Windows;

using VR.MassPackagePurger.UI.Views;
using VR.MassPackagePurger.ViewModels.Interfaces;

namespace VR.MassPackagePurger.UI.Services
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