using Assembly1.Services.Plugins;
using System.Windows;

namespace Assembly1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            PluginManager pluginManager = new PluginManager();
            pluginManager.Manage();
        }
    }
}