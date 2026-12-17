using System.Runtime.InteropServices;

namespace VR.MassPackagePurger.UI.Helpers.Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}