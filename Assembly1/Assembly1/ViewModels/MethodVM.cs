using Assembly1.Models;
using Assembly1.Stores;
using System.Diagnostics;
using System.Reflection;

namespace Assembly1.ViewModels
{
    public class MethodVM : ViewModelBase
    {
        private SelectionStore selectionStore;
        private Dictionary<ParameterInfo, StoredVariable> matchedParameter;

        public PluginTypeInfo? SelectedClass
        {
            get
            {
                return this.selectionStore.SelectedClass;
            }
            set
            {
                this.selectionStore.SelectedClass = value;
            }
        }

        public IReadOnlyList<PluginTypeInfo>? Classes
        {
            get
            {
                if (selectionStore.SelectedPlugin == null)
                {
                    return null;
                }

                return this.selectionStore.SelectedPlugin.Types;
            }
        }

        public MethodInfo? SelectedMethod
        {
            get
            {
                return this.selectionStore.SelectedMethod;
            }
            set
            {
                this.selectionStore.SelectedMethod = value;
            }
        }

        public MethodInfo[]? Methods
        {
            get
            {
                if (selectionStore.SelectedClass == null)
                {
                    return null;
                }

                return this.selectionStore.SelectedClass.MethodInfos;
            }
        }

        public ConstructorInfo? SelectedConstructor
        {
            get
            {
                return this.selectionStore.SelectedConstructor;
            }
            set
            {
                this.selectionStore.SelectedConstructor = value;
            }
        }

        public ConstructorInfo[]? Constructors
        {
            get
            {
                if (selectionStore.SelectedClass == null)
                {
                    return null;
                }

                return this.selectionStore.SelectedClass.ConstructorInfos;
            }
        }

        public ParameterInfo[]? Parameters
        {
            get
            {
                if (this.selectionStore.SelectedMethod != null)
                {
                    return this.selectionStore.SelectedMethod.GetParameters();
                }
                else if (this.selectionStore.SelectedConstructor != null)
                {
                    return this.selectionStore.SelectedConstructor.GetParameters();
                }

                return null;
            }
        }

        public ParameterInfo? SelectedParameter
        {
            get
            {
                return this.selectionStore.SelectedParameter;
            }
            set
            {
                this.selectionStore.SelectedParameter = value;
            }
        }

        public MethodVM(SelectionStore selectionStore)
        {
            this.selectionStore = selectionStore;
            this.selectionStore.SelectionChanged += OnSelectionChanged;
        }

        private void OnSelectionChanged(object? sender, SelectionChangedEventArgs eventArgs)
        {
            Debug.WriteLine($"selection changed for lists with selection changed object: {eventArgs.ChangedSelection}");
            switch (eventArgs.ChangedSelection)
            {
                case nameof(selectionStore.SelectedPlugin):
                    OnPropertyChanged(nameof(this.Classes));
                    break;

                case nameof(selectionStore.SelectedClass):
                    OnPropertyChanged(nameof(this.Methods));
                    OnPropertyChanged(nameof(this.Constructors));
                    break;

                case nameof(selectionStore.SelectedMethod):
                    OnPropertyChanged(nameof(this.SelectedConstructor));
                    OnPropertyChanged(nameof(this.Parameters));
                    break;

                case nameof(selectionStore.SelectedConstructor):
                    OnPropertyChanged(nameof(this.SelectedMethod));
                    OnPropertyChanged(nameof(this.Parameters));
                    break;
            }
        }
    }
}
