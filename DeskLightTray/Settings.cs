using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public static class Settings
    {
        public static string MainBlynkUrl { get; } = "https://ny3.blynk.cloud/external/api/";
        public static string BlynkToken { get; } = "?token=bOoMcfbxrjWPmveMqIv-yb_wh6NUHm_V&";
    }

    public class Light
    {
        public LightType Type;
        public Pins Pins;
        public Options SupportedOptions;
        public Animations? Animations;
        public ToolStripMenuItem? menuItem = null;

        public Light()
        {
            Pins = new Pins();
            SupportedOptions = new Options(Pins);
        }
    }

    public enum LightType
    {
        Overhead = 4,
        Ambient = 9,
        Swing = 14
    }

    public class Pins
    {
        public int power;
        public int brightness;
        public int? red;
        public int? green;
        public int? blue;
        public int? animation;
        public int? sync;
        public int? reset;
    }

    public class Options
    {
        private Dictionary<OptionItems, int?> pinDictionary = new Dictionary<OptionItems, int?>();

        public Options(Pins? pins)
        {
            if(pins == null)
            {
                return;
            }
            if(pins.power > 0)
            {
                pinDictionary.Add(OptionItems.Power, pins.power);
            }
            if(pins.brightness > 0)
            {
                pinDictionary.Add(OptionItems.Brightness, pins.brightness);
            }
            if(pins.red.HasValue)
            {
                pinDictionary.Add(OptionItems.Color, pins.red);
                pinDictionary.Add(OptionItems.ColorRed, pins.red);
                pinDictionary.Add(OptionItems.ColorGreen, pins.green);
                pinDictionary.Add(OptionItems.ColorBlue, pins.blue);
            }
            if (pins.animation.HasValue)
            {
                pinDictionary.Add(OptionItems.Animation, pins.animation);
            }
            if (pins.sync.HasValue)
            {
                pinDictionary.Add(OptionItems.Sync, pins.sync);
            }
            if (pins.reset.HasValue)
            {
                pinDictionary.Add(OptionItems.Reset, pins.reset);
            }
        }

        public List<OptionItems> GetSupportedOptions()
        {
            return pinDictionary.Keys.ToList();
        }

        public int? GetPinByOption(OptionItems option)
        {
            return pinDictionary[option];
        }

        private static Dictionary<OptionItems, int> DefaultOptionSettings()
        {
            return new Dictionary<OptionItems, int>()
            {
                {OptionItems.Power, 0 },
                {OptionItems.Brightness, 255 },
                {OptionItems.ColorRed, 255 },
                {OptionItems.ColorGreen, 255 },
                {OptionItems.ColorBlue, 255 },
                {OptionItems.Animation, 0 }
            };
        }

        public static int GetDefaultForOption(OptionItems option)
        {
            return DefaultOptionSettings().Where(x => x.Key == option).FirstOrDefault().Value;
        }
    }

    public enum OptionItems
    {
        Power,
        Brightness,
        Color,
        ColorRed,
        ColorGreen,
        ColorBlue,
        Animation,
        Sync,
        Reset
    }

    

    public class Animations
    {
        private List<AnimationOptions> animations = new List<AnimationOptions>();

        public Animations(List<AnimationOptions> availableAnimations)
        {
            this.animations = availableAnimations;
        }

        public Animations(bool fillAll = false)
        {
            if(fillAll)
                animations.AddRange(Enum.GetValues<AnimationOptions>());
        }

        public List<AnimationOptions> GetSupportedAnimations()
        {
            return animations ?? new List<AnimationOptions>();
        }
    }

    public enum AnimationOptions
    {
        None,
        Rainbow,
        RainbowGlitter,
        Confetti,
        SineWave,
        Juggle,
        BPM
    }

    public class MenuItemData
    {
        public string type;
        public ToolStripMenuItem? menuItem;

        public MenuItemData(string type, ToolStripMenuItem? menuItem)
        {
            this.type = type;
            this.menuItem = menuItem;
        }
    }
}
