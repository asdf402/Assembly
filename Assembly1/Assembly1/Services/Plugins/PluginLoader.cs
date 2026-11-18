namespace Assembly1.Services.Plugins
{
    using System.Reflection;
    using System.IO;

    /// <summary>
    /// plugins laden
    /// </summary>
    public class PluginLoader
    {
        public Assembly Load(string assemblyPath)
        {
            return Assembly.LoadFrom(assemblyPath);
        }
    }
}
