using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public class LightService : IMenuService
    {
        private BlynkConnectionService ConnectionService;
        private List<Light> Lights;
        public static List<Keys> HotKeys = new List<Keys> { Keys.F1, Keys.F2, Keys.F3 };

        public LightService()
        {
            this.ConnectionService = new BlynkConnectionService();
            Lights = Seeds.GetLights();

            foreach(Light light in Lights)
            {
                light.SupportedOptions = new Options(light.Pins);
                if(light.SupportedOptions.GetSupportedOptions().Contains(OptionItems.Animation))
                {
                    light.Animations = new Animations(true);
                }
            }
        }

        public async Task<int> GetLightOption(LightType LightKind, OptionItems Option)
        {
            int pin = Lights.Where(x => x.Type == LightKind && x.SupportedOptions.GetPinByOption(Option).HasValue).Select(x => (int)x.SupportedOptions.GetPinByOption(Option)!).FirstOrDefault();
            return await ConnectionService.GetStatusByPin(pin);
        }

        public async Task SetLightOption(LightType LightKind, OptionItems Option, int newValue)
        {
            int pin = Lights.Where(x => x.Type == LightKind && x.SupportedOptions.GetPinByOption(Option).HasValue).Select(x => (int)x.SupportedOptions.GetPinByOption(Option)!).FirstOrDefault();
            await ConnectionService.SetByPin(pin, newValue);
        }

        public async Task<Dictionary<OptionItems, int>> GetAllCurrentSettings(LightType LightKind)
        {
            var SettingsDictionary = new Dictionary<OptionItems, int>();
            List<OptionItems> availableSettings = Lights.Where(x => x.Type == LightKind).Select(x => x.SupportedOptions.GetSupportedOptions()).FirstOrDefault()!;
            foreach(OptionItems option in availableSettings)
            {
                SettingsDictionary.Add(option, await GetLightOption(LightKind, option));
            }
            return SettingsDictionary;
        }

        public List<LightType> GetAvailableLights()
        {
            return Lights.Select(x => x.Type).ToList();
        }

        public async Task<List<ToolStripMenuItem>> GetAllContextMenuOptions()
        {
            await SetupMenuItems();
            var mainItems = Lights.Where(x => x.menuItem != null).Select(x => x.menuItem!).ToList();
            mainItems.AddRange(GetQuickOptionMenuItems());
            return mainItems;
        }

        public async Task SetupMenuItems()
        {
            foreach(var light in GetAvailableLights())
            {
                var currentLight = Lights.Where(x => x.Type == light).FirstOrDefault();
                if(currentLight == null)
                {
                    continue;
                }
                
                currentLight.menuItem = new ToolStripMenuItem(light.ToString());
                foreach(var lightOption in currentLight.SupportedOptions.GetSupportedOptions())
                {
                    // Look for special cases
                    switch (lightOption)
                    {
                        // Power should display on or off (for what it would toggle to)
                        case OptionItems.Power:
                            var state = await GetLightOption(currentLight.Type, lightOption);
                            var menuItem = new ToolStripMenuItem(lightOption.ToString(), null, ActionCallback);
                            menuItem.Checked = state == 1;
                            currentLight.menuItem.DropDownItems.Add(menuItem);
                            break;

                        // Dont show specific color options
                        case OptionItems.ColorRed:
                        case OptionItems.ColorGreen:
                        case OptionItems.ColorBlue:
                            break;

                        case OptionItems.Animation:
                            var animationItem = new ToolStripMenuItem(lightOption.ToString());
                            foreach(var item in currentLight.Animations!.GetSupportedAnimations())
                            {
                                animationItem.DropDownItems.Add(item.ToString(), null, ActionCallback);
                            }
                            currentLight.menuItem.DropDownItems.Add(animationItem);
                            break;

                        case OptionItems.Sync:
                            var syncState = await GetLightOption(currentLight.Type, lightOption);
                            var newMenuOption = new ToolStripMenuItem(lightOption.ToString(), null, ActionCallback);
                            newMenuOption.Checked = syncState == 1;
                            currentLight.menuItem.DropDownItems.Add(newMenuOption);
                            break;

                        // all else add the option name
                        default:
                            currentLight.menuItem.DropDownItems.Add(lightOption.ToString(), null, ActionCallback);
                            break;
                    }
                }
            }
        }

        async void ActionCallback(Object? sender, EventArgs e)
        {
            if (sender != null) {
                var senderString = sender.ToString() ?? string.Empty;
                senderString = senderString.Contains(" ") ? senderString.Substring(0, senderString.IndexOf(" ")) : senderString;

                if(!Enum.TryParse(((ToolStripDropDownItem)sender!).OwnerItem.Text, out LightType currentType)) { Enum.TryParse(((ToolStripDropDownItem)sender!).OwnerItem.OwnerItem.Text, out currentType); }
                Enum.TryParse(senderString, out OptionItems option);
                if(Enum.TryParse(senderString, out AnimationOptions animationOption)) { option = OptionItems.Animation; }
                switch (option)
                {
                    case OptionItems.Power:
                        var param = await GetLightOption(currentType, option) == 1 ? 0 : 1;
                        await SetLightOption(currentType, option, param);
                        break;
                    case OptionItems.Brightness:
                        var currentBrightness = await GetLightOption(currentType, option);
                        var brightnessForm = new BrightnessForm(this, currentType, currentBrightness);
                        brightnessForm.ShowDialog();
                        break;
                    case OptionItems.Color:
                        var colorForm = new ColorDialog();
                        colorForm.Color = Color.FromArgb(
                            await GetLightOption(currentType, OptionItems.ColorRed),
                            await GetLightOption(currentType, OptionItems.ColorGreen),
                            await GetLightOption(currentType, OptionItems.ColorBlue));
                        colorForm.ShowDialog();

                        await SetLightOption(currentType, OptionItems.ColorRed, colorForm.Color.R);
                        await SetLightOption(currentType, OptionItems.ColorGreen, colorForm.Color.G);
                        await SetLightOption(currentType, OptionItems.ColorBlue, colorForm.Color.B);

                        break;
                    case OptionItems.Animation:
                        await SetLightOption(currentType, OptionItems.Animation, (int)animationOption);
                        break;
                    case OptionItems.Sync:
                        var newVal = await GetLightOption(currentType, option) == 1 ? 0 : 1;
                        await SetLightOption(currentType, option, newVal);
                        break;
                    case OptionItems.Reset:
                        await SetLightOption(currentType, option, 1);
                        break;
                }
            }
        }

        #region QuickOptions

        public List<ToolStripMenuItem> GetQuickOptionMenuItems()
        {
            var menuItems = new List<ToolStripMenuItem>();
            menuItems.Add(new ToolStripMenuItem("Game Option", null, GameOption));
            menuItems.Add(new ToolStripMenuItem("Defaults (All Off)", null, DefaultSettings));

            return menuItems;
        }

        async void GameOption(object? sender, EventArgs e)
        {
            await SetLightOption(LightType.Overhead, OptionItems.Sync, 1);
            await SetLightOption(LightType.Overhead, OptionItems.Animation, 5);
            await SetLightOption(LightType.Overhead, OptionItems.Brightness, 10);
            await SetLightOption(LightType.Overhead, OptionItems.Power, 1);
        }

        async void DefaultSettings(object? sender, EventArgs e)
        {
            foreach(var light in Lights)
            {
                foreach (var item in light.SupportedOptions.GetSupportedOptions())
                {
                    if(item != OptionItems.Reset)
                        await SetLightOption(light.Type, item, Options.GetDefaultForOption(item));
                }
            }
        }

        #endregion QuickOptions

        #region Hotkey Actions 

        public async Task HotkeyActions(Keys key)
        {
            switch (key)
            {
                case Keys.F1:
                    await HotkeyToggleOverhead();
                    break;
                case Keys.F2:
                    GameOption(this, new EventArgs());
                    break;
                case Keys.F3:
                    DefaultSettings(this, new EventArgs());
                    break;
            }
        }

        public async Task HotkeyToggleOverhead()
        {
            var state = await GetLightOption(LightType.Overhead, OptionItems.Power);
            await SetLightOption(LightType.Overhead, OptionItems.Power, (state == 1 ? 0 : 1));
        }

        #endregion Hotkey Actions
    }
}
