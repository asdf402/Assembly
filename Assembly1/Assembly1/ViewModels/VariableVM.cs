using Assembly1.Commands;
using Assembly1.Models;
using Assembly1.Stores;
using System.Windows.Input;

namespace Assembly1.ViewModels
{
    public class VariableVM : ViewModelBase
    {
        private VariableStore variableStore;
        private SelectionStore selectionStore;
        private string? name;
        private string? value;
        private Type? selectedType;
        private RelayCommand addVariableCommand;
        private RelayCommand removeVariableCommand;

        public StoredVariable? SelectedVariable
        {
            get
            {
                return this.selectionStore.SelectedVariable;
            }
            set
            {
                if (this.selectionStore.SelectedVariable == value)
                {
                    return;
                }

                this.selectionStore.SelectedVariable = value;
                this.VariableInputChanged(
                    nameof(this.SelectedVariable),
                    this.removeVariableCommand);
            }
        }

        public ICommand? AddVariableCommand
        {
            get
            {
                return this.addVariableCommand;
            }
        }

        public ICommand? RemoveVariableCommand
        {
            get
            {
                return this.removeVariableCommand;
            }
        }

        public string? Name
        {
            get
            {
                return this.name;
            }
            set
            {
                if (this.name == value)
                {
                    return;
                }

                this.name = value;
                VariableInputChanged(
                    nameof(this.Name),
                    this.addVariableCommand);
            }
        }

        public string? Value
        {
            get
            {
                return this.value;
            }
            set
            {
                if (this.value == value)
                {
                    return;
                }

                this.value = value;
                VariableInputChanged(
                    nameof(this.Value),
                    this.addVariableCommand);
            }
        }

        public Type? SelectedType
        {
            get
            {
                return this.selectedType;
            }
            set
            {
                if (this.selectedType == value)
                {
                    return;
                }

                this.selectedType = value;
                VariableInputChanged(
                    nameof(this.SelectedType),
                    this.addVariableCommand);
            }
        }

        public List<StoredVariable>? StoredVariables
        {
            get
            {
                return this.variableStore.GetAll();
            }
        }

        public List<Type> AvailableTypes { get; }

        public VariableVM(VariableStore variableStore, SelectionStore selectionStore)
        {
            this.variableStore = variableStore;
            this.selectionStore = selectionStore;
            this.AvailableTypes = new List<Type>()
            {
                typeof(int),
                typeof(double),
                typeof(string),
                typeof(bool),
            };

            this.addVariableCommand =
                new RelayCommand(this.AddVariable, this.CanAddVariable);
            this.removeVariableCommand =
                new RelayCommand(this.RemoveVariable, this.CanRemoveVariable);

            this.variableStore.VariableAdded += this.OnVariableStoreChanged;
        }

        private void OnVariableStoreChanged(object? sender, EventArgs eventArgs)
        {
            this.OnPropertyChanged(nameof(this.StoredVariables));
        }

        private void VariableInputChanged(string changedPropertyName, RelayCommand command)
        {
            command.FireCanExecuteChanged();
            this.OnPropertyChanged(changedPropertyName);
        }

        private bool CanAddVariable(object? parameter)
        {
            return
                !string.IsNullOrWhiteSpace(this.Name) &&
                this.SelectedType != null &&
                !string.IsNullOrWhiteSpace(this.Value);
        }

        private void AddVariable(object? parameter)
        {
            if (string.IsNullOrWhiteSpace(this.Name) ||
                this.SelectedType == null ||
                string.IsNullOrWhiteSpace(this.Value))
            {
                throw new ArgumentNullException(
                     "ein argument der zu hinzufügenden variable ist null:" +
                    $"name: {this.Name}, type: {this.SelectedType}, value: {this.Value}");
            }

            try
            {
                this.variableStore.AddVariable(
                    new StoredVariable(
                        this.Name,
                        this.SelectedType,
                        this.Value));
            }
            catch (Exception ex)
            {
            }

            this.Name = null;
            this.SelectedType = null;
            this.Value = null;
        }

        public bool CanRemoveVariable(object? parameter)
        {
            return this.SelectedVariable != null;
        }

        public void RemoveVariable(object? parameter)
        {
            if (this.SelectedVariable == null)
            {
                throw new ArgumentException(
                    $"die zu entfernende variable ist null: {this.SelectedVariable}");
            }

            this.variableStore.RemoveVariable(this.SelectedVariable);
            this.SelectedVariable = null;
        }
    }
}
