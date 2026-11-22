using Assembly1.Models;
using Assembly1.Stores;
using System.Diagnostics;

namespace Assembly1.ViewModels
{
    public class PluginVM : ViewModelBase
    {
        private PluginInfo? selectedPlugin;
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
                return this.selectedPlugin;
            }
            set
            {
                if (this.selectedPlugin == value)
                {
                    return;
                }

                this.selectedPlugin = value;
                Debug.WriteLine("ausgewähltes plugin: " + value?.FileName);
                OnPropertyChanged(nameof(this.SelectedPlugin));
            }
        }

        public PluginVM(PluginStore pluginStore)
        {
            this.pluginStore = pluginStore;
            pluginStore.PluginAdded += OnPluginAdded;
        }

        private void OnPluginAdded(object? sender, PluginAddedEventArgs e)
        {
            OnPropertyChanged(nameof(this.Plugins));
        }
    }
}
