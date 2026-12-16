using System.Windows;

using VR.BcuReforged.UI.Views;
using VR.BcuReforged.ViewModels.Interfaces;

namespace VR.BcuReforged.UI.Services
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
