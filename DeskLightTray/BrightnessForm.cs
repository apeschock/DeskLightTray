using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeskLightTray
{
    public partial class BrightnessForm : Form
    {
        private LightService? serviceLink;
        private WizLightService? wizServiceLink;
        private LightType type;
        public BrightnessForm(LightService link, LightType type, int currentValue)
        {
            InitializeComponent();
            serviceLink = link;
            this.type = type;
            BrightnessSlider.Value = currentValue;
            BrightnessUpDown.Value = currentValue;
        }

        public BrightnessForm(WizLightService service, int currentValue, int maxBrightness)
        {
            InitializeComponent();
            wizServiceLink = service;
            BrightnessSlider.Maximum = maxBrightness;
            BrightnessUpDown.Maximum = maxBrightness;
            BrightnessSlider.Value = currentValue;
            BrightnessUpDown.Value = currentValue;
        }

        private void BrightnessSlider_Scroll(object sender, EventArgs e)
        {
            BrightnessUpDown.Value = BrightnessSlider.Value;
        }

        private async void BrightnessUpDown_ValueChanged(object sender, EventArgs e)
        {
            BrightnessSlider.Value = (int)BrightnessUpDown.Value;
            if(serviceLink != null)
            {
                await serviceLink.SetLightOption(type, OptionItems.Brightness, BrightnessSlider.Value);
            }
            else if(wizServiceLink != null)
            {
                await wizServiceLink.DimLight(BrightnessSlider.Value);
            }
        }
    }
}
