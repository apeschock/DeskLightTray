using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    internal class DeskLightTrayContext : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private List<MenuItemData> currentMenuItems = new List<MenuItemData>();
        private ContextMenuStrip menuStrip = new ContextMenuStrip();
        private List<IMenuService> menuServices;

        public DeskLightTrayContext()
        {
            menuServices = Seeds.GetServiceMenus();

            trayIcon = new NotifyIcon()
            {
                Icon = Resources.AppIcon,
                ContextMenuStrip = menuStrip,
                Visible = true
            };
            trayIcon.Click += TrayIcon_Click;
            menuStrip.Opening += menuOpening;
            menuStrip.Closing += MenuStrip_Closing;
            setupMenuItems();
        }

        public async void setupMenuItems()
        {
            menuStrip.Items.Clear();
            
            if (!GetNetworkState())
            {
                menuStrip.Items.Add(new ToolStripMenuItem("No Network Connection Detected"));
                return;
            }

            foreach (var service in Seeds.GetServiceMenus())
            {
                menuStrip.Items.AddRange((await service.GetAllContextMenuOptions()).ToArray());
            }
        }

        public bool GetNetworkState()
        {
            return System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable();
        }

        #region EventHandlers

        void Exit(object? sender, EventArgs e)
        {
            trayIcon.Visible = false;
            Application.Exit();
        }

        void menuOpening(object? sender, EventArgs e)
        {
            setupMenuItems();
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);
        private void TrayIcon_Click(object? sender, EventArgs e)
        {
            //unsub from click event then click
            trayIcon.Click -= TrayIcon_Click;
            const int rightDown = 0x08;
            const int rightUp = 0x10;
            var args = (MouseEventArgs)e;

            //Only right click if the user did left or else the menu tries to populate twice
            if (args.Button == MouseButtons.Left)
                mouse_event(rightDown | rightUp, (uint)Control.MousePosition.X, (uint)Control.MousePosition.Y, 0, 0);
        }

        private void MenuStrip_Closing(object? sender, ToolStripDropDownClosingEventArgs e)
        {
            //resubscribe to the click event for next time
            trayIcon.Click += TrayIcon_Click;
        }

        #endregion EventHandlers

        #region CustomArguments

        public class LightTypeArgs : EventArgs
        {
            public LightType light { get; set; }
            public bool newState { get; set; }
        }

        #endregion CustomArguments
    }
}
