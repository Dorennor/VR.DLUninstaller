using System.Runtime.InteropServices;

namespace VR.MassPackagePurger.ViewModels.Helpers.Native
{
    internal static partial class NativeMethods
    {
        [LibraryImport("shlwapi.dll", StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int StrCmpLogicalW(string first, string second);
    }
}