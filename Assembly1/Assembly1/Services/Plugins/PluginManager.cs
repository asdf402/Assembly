namespace Assembly1.Services.Plugins
{
    using System.Diagnostics;
    using System.Reflection;

    /// <summary>
    /// koordiniert den plugin ablauf
    /// </summary>
    public class PluginManager
    {
        private PluginLoader pluginLoader;

        public PluginManager()
        {
            pluginLoader = new PluginLoader();
        }

        public void Manage()
        {
            Assembly assembly = pluginLoader.Load("C:\\Users\\karlk\\programing-training\\programmieren-WH\\Assembly\\Assembly1\\Tests\\Plugin\\bin\\Debug\\Plugin.dll");
        }
    }
}
