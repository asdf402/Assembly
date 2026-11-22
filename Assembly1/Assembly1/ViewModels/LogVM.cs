using Assembly1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assembly1.ViewModels
{
    public class LogVM
    {
        private PluginInfo? selectedPlugin;

        public LogVM(PluginInfo? selectedPlugin)
        {
            this.selectedPlugin = selectedPlugin;
        }
    }
}
