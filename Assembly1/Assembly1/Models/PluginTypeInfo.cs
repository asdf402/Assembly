using System.Reflection;

namespace Assembly1.Models
{
    /// <summary>
    /// Repräsentiert einen gefundenen, attributierten typ mit dessen namen, beschreibung und reflectin-information.
    /// </summary>
    public class PluginTypeInfo
    {
        private Type type;
        private string name;
        private string description;
        private Func<MethodInfo[]> getMethods;
        private Func<ConstructorInfo[]> getConstructors;

        public PluginTypeInfo(Type type, string name, string description, Func<MethodInfo[]> getMethods, Func<ConstructorInfo[]> getConstructors)
        {
            this.type = type;
            this.name = name;
            this.description = description;
            this.getMethods = getMethods;
            this.getConstructors = getConstructors;
        }
    }
}
