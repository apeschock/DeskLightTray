using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public class UdpService
    {
        UdpClient client;
        string DefaultIpAddress = Properties.Settings.Default.IpAddress;
        const int UdpPort = 38899;
        IPEndPoint? EndPoint;
        IPAddressForm? IPAddressForm;

        private const int Timeout = 1000;

        public UdpService() 
        {
            client = new UdpClient();
            this.SetIP(DefaultIpAddress);
            IPAddressForm = new IPAddressForm(this);
        }

        public async Task SendUpd(string command)
        {
            byte[] buffer = Encoding.ASCII.GetBytes(command);

            await client.SendAsync(buffer, buffer.Length, EndPoint);
        }

        public string ReceiveUdp()
        {
            var task = client.ReceiveAsync();

            Task.WaitAny(task, Task.Delay(Timeout));
            if(task.IsCompleted)
                return Encoding.UTF8.GetString(task.Result.Buffer);
            else
                throw new NotSupportedException("Failed to receive UDP data.");
        }

        private void ResetClient()
        {
            client.Close();
            client.Dispose();
            client = new UdpClient();
        }

        public void SetIP(IPAddress ip)
        {
            EndPoint = new IPEndPoint(ip, UdpPort);
            ResetClient();
            Properties.Settings.Default.IpAddress = ip.ToString();
            Properties.Settings.Default.Save();
        }

        public void SetIP(string ip)
        {
            if (IPAddress.TryParse(ip, out IPAddress? ipAddress))
                SetIP(ipAddress);
            else
                throw new ArgumentException("Failed to change the IP Address");
        }

        public string GetIP()
        {
            return EndPoint!.Address.ToString();
        }

        public void OpenIpAddressForm()
        {
            IPAddressForm?.SetDisplayedIP(this.GetIP());
            IPAddressForm?.SetDesktopLocation(Cursor.Position.X - 200, Cursor.Position.Y - 200);
            IPAddressForm?.ShowDialog();
        }
    }
}
