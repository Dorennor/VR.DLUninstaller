using System.Runtime.InteropServices;

namespace VR.BcuReforged.UI.Helpers.Native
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
