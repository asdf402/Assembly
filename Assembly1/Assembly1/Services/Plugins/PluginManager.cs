namespace Assembly1.Services.Plugins
{
    using Assembly1.Models;
    using System.IO;
    using System.Reflection;
    using Assembly1.Stores;

    /// <summary>
    /// koordiniert den plugin ablauf
    /// </summary>
    public class PluginManager : IDisposable
    {
        private PluginDirectoryWatcher pluginDirectoryWatcher;
        private PluginLoader pluginLoader;
        private PluginAnalyzer pluginAnalyzer;
        private PluginStore plugins;
        private bool isDisposed;
        private readonly object syncroot;

        public PluginManager(PluginStore plugins)
        {
            this.pluginDirectoryWatcher = new PluginDirectoryWatcher();
            this.pluginLoader = new PluginLoader();
            this.pluginAnalyzer = new PluginAnalyzer();
            this.plugins = plugins;
            this.isDisposed = false;
            this.syncroot = new object();
        }

        public void Manage()
        {
            string directoryPath = GetPluginDirectoryPath();

            this.pluginDirectoryWatcher.AssemblyFound += OnAssemblyFound;
            this.pluginDirectoryWatcher.Start(directoryPath);

            string[] files = Directory.GetFiles(directoryPath, "*.dll");

            foreach (string file in files)
            {
                OnAssemblyFound(this, new AssemblyFoundEventArgs(file));
            }
        }

        public void Dispose()
        {
            this.pluginDirectoryWatcher.AssemblyFound -= OnAssemblyFound;
            this.pluginDirectoryWatcher.Dispose();
            this.isDisposed = true;
        }

        private string GetPluginDirectoryPath()
        {
            return Path.Combine(
                AppContext.BaseDirectory,
                "Plugins");

        }

        private void OnAssemblyFound(object? sender, AssemblyFoundEventArgs eventArgs)
        {
            try
            {
                Assembly assembly = pluginLoader.Load(eventArgs.AssemblyPath);

                List<PluginTypeInfo> pluginTypeInfos;
                lock (this.syncroot)
                {
                    pluginTypeInfos = pluginAnalyzer.Analyze(assembly);
                }

                plugins.Add(
                    new PluginInfo(assembly, eventArgs.AssemblyPath, pluginTypeInfos));
            }
            catch (Exception)
            {
                throw new Exception("fehler beim gefundenen assembly");
            }
            finally
            {
                pluginDirectoryWatcher.Dispose();
            }

        }
    }
}
