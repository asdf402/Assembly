using System.Reflection;

namespace Assembly1.Models
{
    /// <summary>
    /// Repräsentiert einen gefundenen, attributierten typ mit dessen namen, beschreibung und reflectin-information.
    /// </summary>
    public class PluginTypeInfo
    {
        public Type Type { get; }

        public string Name { get; }

        public string Description { get; }

        public MethodInfo[] MethodInfos { get; }

        public ConstructorInfo[] ConstructorInfos { get; }

        public PluginTypeInfo(Type type, string name, string description, MethodInfo[] methodInfos, ConstructorInfo[] constructorInfos)
        {
            this.Type = type;
            this.Name = name;
            this.Description = description;
            this.MethodInfos = methodInfos;
            this.ConstructorInfos = constructorInfos;
        }
    }
}
