namespace Assembly1.Models
{
    public class StoredVariable
    {
        public string Name { get; }

        public Type Type { get; }

        public object Value { get; }


        public StoredVariable(string name, Type type, string value)
        {
            object? convertedValue = Convert.ChangeType(value, type);
            if (convertedValue == null)
            {
                throw new ArgumentException("typ und wert passen nicht zusammen");
            }

            this.Name = name;
            this.Type = type;
            this.Value = value;
        }
    }
}
