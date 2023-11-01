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
        const string DefaultIpAddress = "10.0.0.31";
        const int UdpPort = 38899;
        IPEndPoint? EndPoint;
        IPAddressForm? IPAddressForm;

        public UdpService() 
        {
            client = new UdpClient();
            this.SetIP(DefaultIpAddress);
            IPAddressForm = new IPAddressForm(this);
        }

        public async Task SendUpd(string command)
        {
            byte[] buffer = Encoding.ASCII.GetBytes(command);

            await client.SendAsync(buffer, buffer.Length, EndPoint);;
        }

        public async Task<string> ReceiveUdp()
        {
            var receiveData = await client.ReceiveAsync();
            return Encoding.UTF8.GetString(receiveData.Buffer);
        }

        public void SetIP(IPAddress ip)
        {
            EndPoint = new IPEndPoint(ip, UdpPort);
        }

        public void SetIP(string ip)
        {
            EndPoint = new IPEndPoint(IPAddress.Parse(ip), UdpPort);
        }

        public string GetIP()
        {
            return EndPoint!.Address.ToString();
        }
    }
}
