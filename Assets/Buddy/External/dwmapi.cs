using System;
using System.Runtime.InteropServices;
using static Buddy.Windows.Global;

namespace Buddy.External
{
    public static class Dwmapi
    {
        [DllImport("Dwmapi.dll")]
	    public static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref Margins margins);
    }
}