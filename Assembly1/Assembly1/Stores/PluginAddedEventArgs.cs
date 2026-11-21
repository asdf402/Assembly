using Assembly1.Models;

namespace Assembly1.Stores
{
    public class PluginAddedEventArgs
    {
        public PluginInfo AddedPlugin;

        public PluginAddedEventArgs(PluginInfo addedPlugin)
        {
            this.AddedPlugin = addedPlugin;
        }
    }
}