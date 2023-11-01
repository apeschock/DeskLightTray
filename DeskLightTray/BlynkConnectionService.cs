using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace DeskLightTray
{
    public class BlynkConnectionService
    {
        private HttpClient httpClient;

        public BlynkConnectionService()
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(Settings.MainBlynkUrl);
        }

        public async Task<int> GetStatusByPin(int pin)
        {
            var response = await httpClient.GetAsync("get" + Settings.BlynkToken + "v" + pin);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return int.Parse(content);
            }
            return 0;
        }

        public async Task SetByPin(int pin, int value)
        {
            var response = await httpClient.GetAsync("update" + Settings.BlynkToken + "v" + pin + "=" + value);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
            }
        }

    }
}
