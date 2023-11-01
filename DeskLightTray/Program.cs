using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DeskLightTray
{
    internal static class Program
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        private static List<Keys>? Hotkeys;

        public static DeskLightTrayContext? MainApplication;
       

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            _hookID = SetHook(_proc);
            ApplicationConfiguration.Initialize();
            MainApplication = new DeskLightTrayContext();
            Hotkeys = Seeds.GetAllHotKeys().Keys.ToList();
            Application.Run(MainApplication);
            UnhookWindowsHookEx(_hookID);
        }

        #region Global Hotkey

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule!)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName!), 0);
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(
        int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr HookCallback(
            int nCode, IntPtr wParam, IntPtr lParam)
        {
            new Task(() => { HotKeyProcess(nCode, wParam, lParam); }).RunSynchronously();
            
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        private static Task HotKeyProcess(int nCode, IntPtr wParam, IntPtr lParam)
        {
            Keys? key = (Keys)Marshal.ReadInt32(lParam);
            if (nCode >= 0 && key != null && (Hotkeys!.Contains(key.Value) || key == Keys.LControlKey))
            {
                if (MainApplication!.GetNetworkState())
                {
                    HotKeyService.ReceiveKey(key.Value, wParam == (IntPtr)WM_KEYDOWN);
                }
            }

            return Task.CompletedTask;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook,
            LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
            IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        #endregion Global Hotkey
    }
}