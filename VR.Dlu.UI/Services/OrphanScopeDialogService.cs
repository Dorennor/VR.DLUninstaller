using System.Windows;

using VR.Dlu.Models.Enums;
using VR.Dlu.UI.Views;
using VR.Dlu.ViewModels.Interfaces;

namespace VR.Dlu.UI.Services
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
