using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DeskLightTray
{
    internal static class Program
    {
        public static DeskLightTrayContext? MainApplication;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            MainApplication = new DeskLightTrayContext();
            Application.Run(MainApplication);
        }
    }
}