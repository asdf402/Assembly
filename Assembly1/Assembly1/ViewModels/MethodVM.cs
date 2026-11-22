using Assembly1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assembly1.ViewModels
{
    public class MethodVM
    {
        private PluginInfo? selectedPlugin;

        public MethodVM(PluginInfo? selectedPlugin)
        {
            this.selectedPlugin = selectedPlugin;
        }
    }
}
