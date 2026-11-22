using Assembly1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assembly1.ViewModels
{
    public class VariableVM
    {
        private PluginInfo? selectedPlugin;

        public VariableVM(PluginInfo? selectedPlugin)
        {
            this.selectedPlugin = selectedPlugin;
        }
    }
}
