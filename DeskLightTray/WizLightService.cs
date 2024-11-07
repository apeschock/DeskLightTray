using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public class WizLightService : IMenuService
    {
        UdpService UdpService;
        LightData currentData;
        const int MAX_BRIGHTNESS = 100;

        public WizLightService()
        {
            UdpService = new UdpService();
            currentData = new LightData();
        }

        public async Task ToggleLight()
        {
            await this.GetState();
            if(currentData.state) {
                await UdpService.SendUpd(WizCommands.Off);
            }
            else
            {
                await UdpService.SendUpd(WizCommands.On);
            }
        }

        public async Task DimLight(int value)
        {
            await this.GetState();
            await UdpService.SendUpd(WizCommands.Dim.ToString() + value + "}}");
        }

        private async Task GetState()
        {
            await UdpService.SendUpd(WizCommands.Pilot);
            var incoming = UdpService.ReceiveUdp();
            if (incoming != null)
            {
                var stringData = incoming.Split("{");
                var lightData = "{" + stringData.Last();
                lightData = lightData.Remove(lightData.Length - 1);
                currentData = JsonConvert.DeserializeObject<LightData>(lightData)!;
            }
            else
            {
                currentData = new LightData();
            }
        }

        public async Task<List<ToolStripMenuItem>> GetAllContextMenuOptions()
        {
            try
            {
                await this.GetState();
                var mainItem = new ToolStripMenuItem("Wiz");

                var powerItem = new ToolStripMenuItem("Power", null, PowerCallback);
                powerItem.Checked = currentData.state;
                mainItem.DropDownItems.Add(powerItem);

                var brightness = new ToolStripMenuItem("Brightness", null, BrightnessCallback);
                mainItem.DropDownItems.Add(brightness);

                var ipAddress = new ToolStripMenuItem("Change IP Address", null, SetIPAddressCallback);
                mainItem.DropDownItems.Add(ipAddress);

                return new List<ToolStripMenuItem> { mainItem };
            }
            catch
            {
                var mainItem = new ToolStripMenuItem("Wiz not Connected");
                mainItem.DropDownItems.Add(new ToolStripMenuItem("Change IP Address", null, SetIPAddressCallback));
                return new List<ToolStripMenuItem>() { mainItem };
            }
        }

        async void PowerCallback(Object? sender, EventArgs e)
        {
            await this.ToggleLight();
        }

        async void BrightnessCallback(Object? sender, EventArgs e)
        {
            await this.GetState();
            BrightnessForm brightnessForm = new BrightnessForm(this, currentData.dimming, MAX_BRIGHTNESS);
            brightnessForm.ShowDialog();
        }

        void SetIPAddressCallback(Object? sender, EventArgs e)
        {
            UdpService?.OpenIpAddressForm();
        }

        public async Task HotkeyActions(Keys key)
        {
            switch(key)
            {
                case Keys.F6:
                    await ToggleLight();
                    break;
            }
        }
    }


    public static class WizCommands
    {
        public static string On = "{\"id\":1,\"method\":\"setState\",\"params\":{\"state\":true}}";
        public static string Off = "{\"id\":1,\"method\":\"setState\",\"params\":{\"state\":false}}";
        public static string Dim = "{\"id\":1,\"method\":\"setState\",\"params\":{\"dimming\":";
        public static string Pilot = "{\"method\":\"getPilot\",\"params\":{}}";
        public static string UnDim = "{\"method\": \"setState\", \"params\":{\"dimming\":100}}";
    }

    //Object for return to parse to
    [JsonObject(Title = "result")]
    public class LightData
    {
        public int rssi { get; set; }
        public bool state { get; set; }
        public int sceneId { get; set; }
        public int temp { get; set; }
        public int dimming { get; set; }
    }
}
