namespace Assembly1.Stores
{
    public class SelectionChangedEventArgs : EventArgs
    {
        public string ChangedSelection { get; }

        public SelectionChangedEventArgs(string changedSelection)
        {
            this.ChangedSelection = changedSelection;
        }
    }
}