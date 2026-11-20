using System;

namespace Attributes
{
    [AttributeUsage(
        AttributeTargets.Class | AttributeTargets.Struct |
        AttributeTargets.Interface | AttributeTargets.Enum |
        AttributeTargets.Delegate, AllowMultiple = false)]
    public class OurPluginAttribute : System.Attribute
    {
        public string Name { get; }
        public string Description { get; }

        public OurPluginAttribute(string name, string description)
        {
            this.Name = name;
            this.Description = description;
        }
    }
}
