using Assembly1.Services.Plugins;
using Assembly1.Stores;
using Assembly1.ViewModels;
using System.Windows;

namespace Assembly1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public PluginManager? pluginManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            SelectionStore selectionStore = new SelectionStore();
            VariableStore variableStore = new VariableStore();
            PluginStore pluginStore = new PluginStore();
            pluginManager = new PluginManager(pluginStore);

            PluginVM pluginVM = new PluginVM(pluginStore, selectionStore);
            MethodVM methodVM = new MethodVM(selectionStore);
            VariableVM variableVM = new VariableVM(variableStore, selectionStore);
            LogVM logVM = new LogVM();
            MainWindowVM mainWindowVM = new MainWindowVM(
                pluginVM,
                methodVM,
                variableVM,
                logVM);

            MainWindow mainWindow = new MainWindow();
            mainWindow.DataContext = mainWindowVM;

            pluginManager.Manage();

            mainWindow.Show();
        }
    }
}
