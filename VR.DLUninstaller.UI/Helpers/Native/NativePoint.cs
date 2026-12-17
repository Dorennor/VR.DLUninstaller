using System.Runtime.InteropServices;

namespace VR.DLUninstaller.UI.Helpers.Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativePoint
    {
        public int X;
        public int Y;
    }
}