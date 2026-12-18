using Assembly1.Models;
using System.Diagnostics;

namespace Assembly1.Stores
{
    public class VariableStore
    {
        private readonly List<StoredVariable> variables;

        public event EventHandler? VariableAdded;

        public VariableStore()
        {
            this.variables = new List<StoredVariable>();
        }

        public void AddVariable(StoredVariable variable)
        {
            if (IsDuplicate(variable))
            {
                throw new ArgumentException("die variable ist bereits vorhanden");
            }

            Debug.WriteLine("variable hinzugefügt");
            this.variables.Add(variable);
            FireVariableStoreChanged();
        }

        public void RemoveVariable(StoredVariable variable)
        {
            Debug.WriteLine("variable gelöscht");
            this.variables.Remove(variable);
            FireVariableStoreChanged();
        }

        private void FireVariableStoreChanged()
        {
            this.VariableAdded?.Invoke(this, new EventArgs());
        }

        private bool IsDuplicate(StoredVariable variable)
        {
            return this.variables.Any(
                existingVariable => string.Equals(
                    existingVariable.Name,
                    variable.Name));
        }

        public List<StoredVariable> GetAll()
        {
            return this.variables.ToList();
        }
    }
}
