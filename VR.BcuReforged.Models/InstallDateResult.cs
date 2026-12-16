using VR.BcuReforged.Models.Enums;

namespace VR.BcuReforged.Models
{
    public readonly record struct InstallDateResult(DateTime? Date, InstallDateSource Source, bool HasTime = false)
    {
        public static InstallDateResult Unknown { get; } = new(null, InstallDateSource.Unknown);
    }
}
