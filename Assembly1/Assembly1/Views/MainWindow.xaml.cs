
namespace Assembly1
{
    using Assembly1.Services.Plugins;
    using Assembly1.Stores;
    using System.Windows;

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly PluginManager pluginManager;
        public MainWindow()
        {
            InitializeComponent();

            this.pluginManager = new PluginManager(new PluginStore());
            pluginManager.Manage();
        }

        private void PluginView_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}