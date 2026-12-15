using System.Windows;

using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Interfaces
{
    public interface IThemeService
    {
        /// <summary>
        /// Applies theme and accent; <see cref="AppTheme.System"/> follows the Windows setting live.
        /// </summary>
        void Apply(Window window, AppTheme theme, AccentPreset accent);
    }
}
