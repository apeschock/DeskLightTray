using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public static class HotKeyService
    {
        public static bool LCtrlPressed { get; set; } = false;

        public static void ReceiveKey(Keys key, bool keyPressed)
        {
            if (key == Keys.LControlKey)
            {
                LCtrlPressed = keyPressed;
                return;
            }

            if(LCtrlPressed && keyPressed)
            {
                Seeds.GetAllHotKeys()[key].HotkeyActions(key);
            }
        }
    }
}
