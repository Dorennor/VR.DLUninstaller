using System.Runtime.InteropServices;

namespace VR.BulkUninstaller.Helpers.Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativePoint
    {
        public int X;
        public int Y;
    }
}
