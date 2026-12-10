using System.Runtime.InteropServices;

namespace OSK.Toggle.Native.Windows;

public static class NativeMethods
{
    [DllImport("user32.dll", SetLastError = true, CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr GetDesktopWindow();
}