using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeskLightTray
{
    public interface IMenuService
    {
        public Task<List<ToolStripMenuItem>> GetAllContextMenuOptions();
        public Task HotkeyActions(Keys key);
    }
}
