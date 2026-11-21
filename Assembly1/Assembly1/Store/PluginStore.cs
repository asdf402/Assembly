using Assembly1.Models;

namespace Assembly1.Store
{
    public class PluginStore
    {
        private readonly object syncRoot = new object();

        private List<PluginInfo> plugins;

        public PluginStore()
        {
            this.plugins = new List<PluginInfo>();
        }

        public List<PluginInfo> GetAll()
        {
            return this.plugins.ToList();
        }

        public void Add(PluginInfo plugin)
        {
            lock (this.syncRoot)
            {
                if (IsDuplicate(plugin))
                {
                    return;
                }

                this.plugins.Add(plugin);
            }
        }

        private bool IsDuplicate(PluginInfo plugin)
        {
            return this.plugins.Any(
                existingPlugin => existingPlugin.FilePath == plugin.FilePath);
        }
    }
}
