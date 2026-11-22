using Assembly1.Services.Plugins;
using Assembly1.Stores;
using Assembly1.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Input;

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

            PluginStore pluginStore = new PluginStore();
            pluginManager = new PluginManager(pluginStore);

            PluginVM pluginVM = new PluginVM(pluginStore);
            MethodVM methodVM = new MethodVM(pluginVM.SelectedPlugin);
            VariableVM variableVM = new VariableVM(pluginVM.SelectedPlugin);
            LogVM logVM = new LogVM(pluginVM.SelectedPlugin);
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
