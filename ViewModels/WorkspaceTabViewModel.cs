using System.Collections.ObjectModel;
using System.Windows.Input;

namespace LogixTagger;

public class WorkspaceTabViewModel : ViewModelBase
{
    public string Key { get; } = string.Empty;
    public string Title { get; } = string.Empty;

    public ObservableCollection<GridRow> Rows { get; } = new();

    private GridRow? _selectedRow;
    public GridRow? SelectedRow
    {
        get => _selectedRow;
        set
        {
            _selectedRow = value;
            OnPropertyChanged();
        }
    }

    public ICommand CloseCommand { get; }

    public WorkspaceTabViewModel(string key, string title, Action close)
    {
        Key = key;
        Title = title;
        CloseCommand = new RelayCommand(close);
    }
}
