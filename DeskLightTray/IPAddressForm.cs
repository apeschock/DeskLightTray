using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;

namespace DeskLightTray
{
    public partial class IPAddressForm : Form
    {
        private UdpService ServiceLink;
        public IPAddressForm(UdpService serviceLink)
        {
            InitializeComponent();
            this.ServiceLink = serviceLink;
            ipAddressTextBox.Text = serviceLink.GetIP();
        }

        public void SetDisplayedIP(string ip)
        {
            ipAddressTextBox.Text = ip;
        }

        private void applyButton_Click(object sender, EventArgs e)
        {
            IPAddress ip;
            var success = IPAddress.TryParse(ipAddressTextBox.Text, out ip!);

            if (success)
            {
                ServiceLink.SetIP(ip);
                this.Close();
            }
            else
            {
                MessageBox.Show("The address entered was invalid.", "Invalid IP Address");
            }
        }
    }
}
