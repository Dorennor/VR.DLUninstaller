using System.Windows;

using VR.DLUninstaller.Models.Enums;
using VR.DLUninstaller.UI.Views;
using VR.DLUninstaller.ViewModels.Interfaces;

namespace VR.DLUninstaller.UI.Services
{
    public class OrphanScopeDialogService : IOrphanScopeDialogService
    {
        public OrphanLocations? Pick(OrphanLocations current)
        {
            var window = new OrphanScopeWindow(current);

            if (Application.Current.MainWindow is { IsVisible: true } owner)
                window.Owner = owner;

            if (window.ShowDialog() != true)
                return null;

            return window.Locations;
        }
    }
}