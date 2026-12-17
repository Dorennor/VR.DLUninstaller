using System.ComponentModel;
using System.Globalization;

using VR.DLUninstaller.ViewModels;

using VR.DLUninstaller.ViewModels.Helpers;

namespace VR.DLUninstaller.UI.Helpers
{
    /// <summary>
    /// BCU "Show items in groups": groups the list by the column it is sorted by.
    /// </summary>
    public class AppGroupDescription : GroupDescription
    {
        private readonly string sortPath;

        public AppGroupDescription(string sortPath)
        {
            this.sortPath = sortPath;
        }

        public override object GroupNameFromItem(object item, int level, CultureInfo culture)
        {
            if (item is not AppItemViewModel app)
                return string.Empty;

            return AppGroupKeys.Get(app, this.sortPath);
        }
    }
}