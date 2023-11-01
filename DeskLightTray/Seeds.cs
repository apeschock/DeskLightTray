using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public static class Seeds
    {
        public static List<Light> GetLights()
        {
            return new List<Light> 
            { (new Light { Type = LightType.Overhead, Pins = new Pins { power = 4, brightness = 3, red = 0, green = 1, blue = 2, animation = 16, sync = 15, reset = 18 } }),
            (new Light { Type = LightType.Ambient, Pins = new Pins { power = 9, brightness = 8, red = 5, green = 6, blue = 7, animation = 17, sync = 15, reset = 18 } }),
            (new Light { Type = LightType.Swing, Pins = new Pins { power = 14, brightness = 13, red = 10, green = 11, blue = 12, reset = 18 } })};
        }

        public static List<IMenuService> GetServiceMenus()
        {
            return new List<IMenuService> {
                new LightService(),
                new WizLightService()
            };
        }

        public static Dictionary<Keys, IMenuService> GetAllHotKeys()
        {
            return new Dictionary<Keys, IMenuService>
            {
                {Keys.F1, GetServiceMenus().First() },
                {Keys.F2, GetServiceMenus().First() },
                {Keys.F3, GetServiceMenus().First() },
                {Keys.F6, GetServiceMenus().Last() },
            };
        }
    }

    public static class OptionsOverrides
    {
        public static Dictionary<OptionItems, Func<Object?>> CustomOptionCallbacks()
        {
            return new Dictionary<OptionItems, Func<object?>>();
            //return new Dictionary<OptionItems, string> { { OptionItems.Sync, "checkbox" } };
        }
    }
}
