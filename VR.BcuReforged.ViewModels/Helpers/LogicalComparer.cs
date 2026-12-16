using VR.BcuReforged.ViewModels.Helpers.Native;

namespace VR.BcuReforged.ViewModels.Helpers
{
    /// <summary>
    /// Explorer's "natural" order: "Version 3" before "Version 26".
    /// </summary>
    public sealed class LogicalComparer : IComparer<string>
    {
        public static LogicalComparer Instance { get; } = new();

        public int Compare(string? x, string? y)
        {
            return NativeMethods.StrCmpLogicalW(x ?? string.Empty, y ?? string.Empty);
        }
    }
}
