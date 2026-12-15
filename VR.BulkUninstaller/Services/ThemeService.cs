using System.Windows;

using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

using VR.BulkUninstaller.Core.Models.Enums;
using VR.BulkUninstaller.Interfaces;

namespace VR.BulkUninstaller.Services
{
    public class ThemeService : IThemeService
    {
        private bool isWatching;

        public void Apply(Window window, AppTheme theme)
        {
            if (theme == AppTheme.System)
            {
                ApplicationThemeManager.ApplySystemTheme(true);

                if (!this.isWatching)
                {
                    SystemThemeWatcher.Watch(window, WindowBackdropType.Mica, true);
                    this.isWatching = true;
                }

                return;
            }

            if (this.isWatching)
            {
                SystemThemeWatcher.UnWatch(window);
                this.isWatching = false;
            }

            var applicationTheme = ApplicationTheme.Dark;

            if (theme == AppTheme.Light)
                applicationTheme = ApplicationTheme.Light;

            ApplicationThemeManager.Apply(applicationTheme, WindowBackdropType.Mica, true);
        }
    }
}
