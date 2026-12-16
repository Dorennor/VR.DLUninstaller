using System.Windows;

using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Interfaces;
using VR.BulkUninstaller.Views;

namespace VR.BulkUninstaller.Services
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
