namespace Assembly1.Services.Plugins
{
    using Assembly1.Models;
    using System.IO;
    using System.Reflection;
    using Assembly1.Stores;
    using System.Diagnostics;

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

        public PluginManager(PluginStore plugins)
        {
            this.pluginDirectoryWatcher = new PluginDirectoryWatcher();
            this.pluginLoader = new PluginLoader();
            this.pluginAnalyzer = new PluginAnalyzer();
            this.plugins = plugins;
            this.isDisposed = false;
        }

        public void Manage()
        {
            if (isDisposed)
            {
                return;
            }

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

        private async void OnAssemblyFound(object? sender, AssemblyFoundEventArgs eventArgs)
        {
            bool IsFileAvailable = await IsFileAvailableAsync(eventArgs.AssemblyPath);
            if (!IsFileAvailable)
            {
                return;
            }

            try
            {
                Assembly assembly = pluginLoader.Load(eventArgs.AssemblyPath);
                List<PluginTypeInfo> pluginTypeInfos = pluginAnalyzer.Analyze(assembly);

                if (pluginTypeInfos.Count == 0)
                {
                    Debug.WriteLine("das assembly hat niergendst unser attribut");
                    return;
                }

                plugins.Add(
                    new PluginInfo(assembly, eventArgs.AssemblyPath, pluginTypeInfos));
            }
            catch (Exception ex)
            {
                // show in the ui that the dll was wrong or smth
                Debug.WriteLine(
                    $"Fehler beim Laden von {eventArgs.AssemblyPath}: {ex}");
            }
        }

        private async Task<bool> IsFileAvailableAsync(string filePath)
        {
            const short retryAmount = 5;

            for (int retryAttempt = 0; retryAttempt < retryAmount; retryAttempt++)
            {
                try
                {
                    using FileStream fileStream = new FileStream(
                        filePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.None);
                    return true;
                }
                catch (IOException)
                {
                    if (retryAttempt == retryAmount - 1)
                    {
                        return false;
                    }

                    await Task.Delay(200);
                }
            }

            return false;
        }
    }
}
