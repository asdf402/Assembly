using System.IO;
using System.Reflection;

namespace Assembly1.Models
{
    /// <summary>
    /// Repräsentiert ein geladenes plugin
    /// </summary>
    public class PluginInfo
    {
        public Assembly Assembly { get; }

        public string FilePath { get; }
        
        public string FileName
        {
            get
            {
                return Path.GetFileName(this.FilePath);
            }
        }
        
        public IReadOnlyList<PluginTypeInfo> Types { get; }

        public PluginInfo(Assembly assembly, string filePath, IReadOnlyList<PluginTypeInfo> types)
        {
            this.Assembly = assembly;
            this.FilePath = filePath;
            this.Types = types;
        }
    }
}
