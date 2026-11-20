namespace Assembly1.Services.Plugins
{
    using Assembly1.Models;
    using System.IO;
    using System.Reflection;

    /// <summary>
    /// koordiniert den plugin ablauf
    /// </summary>
    public class PluginManager
    {
        private PluginDirectoryWatcher pluginDirectoryWatcher;
        private PluginLoader pluginLoader;
        private PluginAnalyzer pluginAnalyzer;
        private List<PluginInfo> pluginTypes;

        public PluginManager(List<PluginInfo> pluginInfo)
        {
            this.pluginDirectoryWatcher = new PluginDirectoryWatcher();
            this.pluginLoader = new PluginLoader();
            this.pluginAnalyzer = new PluginAnalyzer();
            this.pluginTypes = pluginInfo;
        }

        public void Manage()
        {
            string directoryPath = string.Empty;

            string[] files = Directory.GetFiles(directoryPath, "*.dll");

            foreach (string file in files)
            {
                OnAssemblyFound(this, new AssemblyFoundEventArgs(file));
            }

            this.pluginDirectoryWatcher.AssemblyFound += OnAssemblyFound;
            this.pluginDirectoryWatcher.Start(directoryPath);
        }

        private void OnAssemblyFound(object? sender, AssemblyFoundEventArgs eventArgs)
        {
            Assembly assembly = pluginLoader.Load(eventArgs.AssemblyPath);
            pluginTypes.Add(
                new PluginInfo(assembly, eventArgs.AssemblyPath, pluginAnalyzer.Analyze(assembly)));
        }
    }
}
