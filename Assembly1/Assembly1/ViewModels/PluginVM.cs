using Assembly1.Models;
using Assembly1.Stores;

namespace Assembly1.ViewModels
{
    public class PluginVM : ViewModelBase
    {
        private SelectionStore selectionStore;
        private PluginStore pluginStore;

        public IReadOnlyList<PluginInfo> Plugins
        {
            get
            {
                return this.pluginStore.GetAll();
            }
        }

        public PluginInfo? SelectedPlugin
        {
            get
            {
                return this.selectionStore.SelectedPlugin;
            }
            set
            {
                this.selectionStore.SelectedPlugin = value;
            }
        }

        public PluginVM(PluginStore pluginStore, SelectionStore selectionStore)
        {
            this.selectionStore = selectionStore;

            this.pluginStore = pluginStore;
            this.pluginStore.PluginAdded += OnPluginAdded;
        }

        private void OnPluginAdded(object? sender, PluginAddedEventArgs e)
        {
            OnPropertyChanged(nameof(this.Plugins));
        }
    }
}
