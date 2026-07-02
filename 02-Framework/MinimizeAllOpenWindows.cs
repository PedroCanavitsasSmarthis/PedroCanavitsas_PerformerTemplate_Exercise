using System;
using System.Runtime.InteropServices;

namespace SmarthisTemplatePerformerPedroC._02Framework
{
    public static class MinimizeAllOpenWindows
    {
        private const int SW_MINIMIZE = 6;

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        public static void Execute()
        {
            try
            {
                EnumWindows(MinimizeWindow, IntPtr.Zero);
            }
            catch (Exception exception)
            {
                Console.WriteLine(string.Format(
                        "Error minimizing all applications: {0}",
                        exception.Message
                    )
                );
            }
        }

        private static bool MinimizeWindow(IntPtr hWnd, IntPtr lParam)
        {
            if (IsWindowVisible(hWnd))
            {
                ShowWindow(hWnd, SW_MINIMIZE);
            }
            return true;
        }
    }
}
