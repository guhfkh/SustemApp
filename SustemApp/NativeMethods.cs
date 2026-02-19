using System.Runtime.InteropServices;

namespace SustemApp
{
    public static class NativeMethods
    {
        [DllImport("kernel32.dll")]
        public static extern bool Beep(uint dwFreq, uint dwDuration);

        [DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool printf(string format, __arglist);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, string msg, string caption, uint type);

        [DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "printf")]
        public static extern int PrintLineFormat(string format, __arglist);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern int MessageBoxA(IntPtr hWnd, string msg, string caption, uint type);
    }
}
