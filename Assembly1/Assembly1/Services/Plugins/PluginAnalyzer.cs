namespace Assembly1.Services.Plugins
{
    using Assembly1.Models;
    using Attributes;
    using System.Diagnostics;
    using System.Reflection;

    /// <summary>
    /// sucht attributierte typen
    /// </summary>
    public class PluginAnalyzer
    {
        public List<PluginTypeInfo> Analyze(Assembly assembly)
        {
            Type[] types = assembly.GetTypes();
            List<PluginTypeInfo> ourAttributeTypes = new List<PluginTypeInfo>();

            foreach (Type type in types)
            {
                OurPluginAttribute? attribute = type.GetCustomAttribute<OurPluginAttribute>();

                if (attribute != null)
                {
                    ourAttributeTypes.Add(new PluginTypeInfo(
                        type,
                        attribute.Name,
                        attribute.Description,
                        type.GetMethods(),
                        type.GetConstructors()));
                }
            }

            return ourAttributeTypes;
        }
    }
}
