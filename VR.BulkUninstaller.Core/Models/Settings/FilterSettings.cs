using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models.Settings
{
    public class FilterSettings
    {
        public bool ShowSystemComponents { get; set; }

        public bool ShowUpdates { get; set; }

        public bool ShowProtected { get; set; }

        public List<AppSource> HiddenSources { get; set; } = [];

        public SizeFilter Size { get; set; }

        public DateFilter InstallDate { get; set; }
    }
}
