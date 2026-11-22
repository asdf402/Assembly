namespace Assembly1.ViewModels
{
    public class MainWindowVM : ViewModelBase
    {
        public PluginVM PluginVM { get; }
        public MethodVM MethodVM { get; }
        public VariableVM VariableVM { get; }
        public LogVM LogVM { get; }

        public MainWindowVM(
            PluginVM pluginVM,
            MethodVM methodVM,
            VariableVM variableVM,
            LogVM logVM)
        {
            this.PluginVM = pluginVM;
            this.MethodVM = methodVM;
            this.VariableVM = variableVM;
            this.LogVM = logVM;
        }
    }
}
