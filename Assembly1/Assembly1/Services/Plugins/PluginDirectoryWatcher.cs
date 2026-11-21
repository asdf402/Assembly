namespace Assembly1.Services.Plugins
{
    using System.Diagnostics;
    using System.IO;
    using System.Windows.Ink;

    /// <summary>
    /// neue dll erkennen
    /// </summary>
    public class PluginDirectoryWatcher : IDisposable
    {
        private FileSystemWatcher? fileSystemWatcher;
        private bool isDisposed = false;

        public event EventHandler<AssemblyFoundEventArgs>? AssemblyFound;

        public void Start(string directoryPath)
        {
            if (this.fileSystemWatcher != null)
            {
                throw new InvalidOperationException("Der watcher wurde bereits gestartet");
            }
            else if (this.isDisposed)
            {
                throw new InvalidOperationException("Der watcher wurde bereits disposed");
            }

            Directory.CreateDirectory(directoryPath);

            this.fileSystemWatcher = new FileSystemWatcher(directoryPath);

            this.fileSystemWatcher.Filter = "*.dll";

            this.fileSystemWatcher.Created += OnAssemblyCreated;

            this.fileSystemWatcher.EnableRaisingEvents = true;
        }


        public void Dispose()
        {
            if (this.fileSystemWatcher == null)
            {
                this.isDisposed = true;
                return;
            }

            this.fileSystemWatcher.Created -= OnAssemblyCreated;
            this.fileSystemWatcher.EnableRaisingEvents = false;
            this.fileSystemWatcher.Dispose();
            this.isDisposed = true;
        }

        private void OnAssemblyCreated(object sender, FileSystemEventArgs assemblyInfo)
        {
            FireAssemblyFound(assemblyInfo.FullPath);
            Debug.WriteLine("assembly hinzugefügt: " + assemblyInfo.FullPath);
        }

        private void FireAssemblyFound(string assemblyPath)
        {
            this.AssemblyFound?.Invoke(this, new AssemblyFoundEventArgs(assemblyPath));
        }
    }
}
