using System.Runtime.InteropServices;

namespace VR.Dlu.UI.Helpers.Native
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativePoint
    {
        public int X;
        public int Y;
    }
}
