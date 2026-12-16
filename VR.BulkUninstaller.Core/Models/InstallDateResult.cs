using VR.BulkUninstaller.Core.Models.Enums;

namespace VR.BulkUninstaller.Core.Models
{
    public readonly record struct InstallDateResult(DateTime? Date, InstallDateSource Source, bool HasTime = false)
    {
        public static InstallDateResult Unknown { get; } = new(null, InstallDateSource.Unknown);
    }
}
