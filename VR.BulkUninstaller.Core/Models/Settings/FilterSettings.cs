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

        /// <summary>
        /// Lower bound for <see cref="SizeFilter.Custom"/>; null = none.
        /// </summary>
        public long? SizeMinBytes { get; set; }

        /// <summary>
        /// Upper bound for <see cref="SizeFilter.Custom"/>; null = none.
        /// </summary>
        public long? SizeMaxBytes { get; set; }

        /// <summary>
        /// First day for <see cref="DateFilter.Custom"/>; null = none.
        /// </summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// Last day (inclusive) for <see cref="DateFilter.Custom"/>; null = none.
        /// </summary>
        public DateTime? DateTo { get; set; }
    }
}
