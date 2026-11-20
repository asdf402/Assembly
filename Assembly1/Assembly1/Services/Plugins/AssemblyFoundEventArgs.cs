namespace Assembly1.Services.Plugins
{
    public class AssemblyFoundEventArgs : EventArgs
    {
        public string AssemblyPath { get; }

        public AssemblyFoundEventArgs(string assemblyPath)
        {
            this.AssemblyPath = assemblyPath;
        }
    }
}
