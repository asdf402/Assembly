using Assembly1.Models;
using System.Diagnostics;
using System.Reflection;

namespace Assembly1.Stores
{
    public class SelectionStore
    {
        private PluginInfo? selectedPlugin;
        private PluginTypeInfo? selectedClass;
        private ConstructorInfo? selectedConstructor;
        private MethodInfo? selectedMethod;
        private ParameterInfo? selectedParameter;
        private StoredVariable? selectedVariable;

        public PluginInfo? SelectedPlugin
        {
            get
            {
                return this.selectedPlugin;
            }
            set
            {
                if (this.selectedPlugin == value)
                {
                    return;
                }

                this.selectedPlugin = value;
                this.SelectedClass = null;
                FireSelectionChanged(nameof(this.SelectedPlugin));
            }
        }

        public PluginTypeInfo? SelectedClass
        {
            get
            {
                return this.selectedClass;
            }
            set
            {
                if (this.selectedClass == value)
                {
                    return;
                }

                this.selectedClass = value;
                this.SelectedMethod = null;
                FireSelectionChanged(nameof(this.SelectedClass));
            }
        }

        public MethodInfo? SelectedMethod
        {
            get
            {
                return this.selectedMethod;
            }
            set
            {
                if (this.selectedMethod == value)
                {
                    return;
                }

                this.selectedMethod = value;
                this.SelectedParameter = null;
                this.selectedConstructor = null;
                FireSelectionChanged(nameof(this.SelectedMethod));
            }
        }

        public ConstructorInfo? SelectedConstructor
        {
            get
            {
                return this.selectedConstructor;
            }
            set
            {
                if (this.selectedConstructor == value)
                {
                    return;
                }

                this.selectedConstructor = value;
                this.SelectedParameter = null;
                this.selectedMethod = null;
                FireSelectionChanged(nameof(this.SelectedConstructor));
            }
        }

        public ParameterInfo? SelectedParameter
        {
            get
            {
                return this.selectedParameter;
            }
            set
            {
                if (this.selectedParameter == value)
                {
                    return;
                }

                this.selectedParameter = value;
                FireSelectionChanged(nameof(this.SelectedParameter));
            }
        }

        public StoredVariable? SelectedVariable
        {
            get
            {
                return this.selectedVariable;
            }
            set
            {
                if (this.selectedVariable == value)
                {
                    return;
                }

                this.selectedVariable = value;
            }
        }

        public event EventHandler<SelectionChangedEventArgs>? SelectionChanged;

        private void FireSelectionChanged(string changedSelection)
        {
            Debug.WriteLine($"selected {changedSelection}");
            this.SelectionChanged?.Invoke(this, new SelectionChangedEventArgs(changedSelection));
        }
    }
}
