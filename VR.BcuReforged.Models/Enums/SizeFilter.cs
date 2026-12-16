namespace VR.BulkUninstaller.Core.Models.Enums
{
    public enum SizeFilter
    {
        Any,
        Over100Mb,
        Over1Gb,
        Over10Gb,
        Unknown,

        /// <summary>
        /// Own range: <see cref="Settings.FilterSettings.SizeMinBytes"/> to <see cref="Settings.FilterSettings.SizeMaxBytes"/>.
        /// </summary>
        Custom,
    }
}
