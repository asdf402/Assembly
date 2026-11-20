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
        private MethodInfo[] methodInfos;
        private ConstructorInfo[] constructorInfos;

        public PluginTypeInfo(Type type, string name, string description, MethodInfo[] methodInfos, ConstructorInfo[] constructorInfos)
        {
            this.type = type;
            this.name = name;
            this.description = description;
            this.methodInfos = methodInfos;
            this.constructorInfos = constructorInfos;
        }
    }
}
