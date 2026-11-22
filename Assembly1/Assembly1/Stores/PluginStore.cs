namespace Assembly1.Stores
{
    using Assembly1.Models;
    using System.Diagnostics;

    public class PluginStore
    {
        private readonly object syncRoot;

        private readonly List<PluginInfo> plugins;

        public event EventHandler<PluginAddedEventArgs>? PluginAdded;

        public PluginStore()
        {
            this.plugins = new List<PluginInfo>();
            this.syncRoot = new object();
        }

        public List<PluginInfo> GetAll()
        {
            lock (this.syncRoot)
            {
                return this.plugins.ToList();
            }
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

            // nicht im lock, um nicht auch beim handeln des events noch zu blockieren
            FirePluginAdded(plugin);
        }

        private void FirePluginAdded(PluginInfo addedPlugin)
        {
            Debug.WriteLine($"pluggin hinzugefügt: {addedPlugin.FileName}");
            this.PluginAdded?.Invoke(this, new PluginAddedEventArgs(addedPlugin));
        }

        private bool IsDuplicate(PluginInfo plugin)
        {
            return this.plugins.Any(
                existingPlugin => string.Equals(
                    existingPlugin.FilePath,
                    plugin.FilePath,
                    StringComparison.OrdinalIgnoreCase));
        }
    }
}
