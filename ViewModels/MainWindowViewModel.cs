using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace LogixTagger;

public class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<TreeNode> TreeItems { get; } = new();
    public ObservableCollection<WorkspaceTabViewModel> Tabs { get; } = new();

    private TreeNode? _selectedNode;
    public TreeNode? SelectedNode
    {
        get => _selectedNode;
        set
        {
            _selectedNode = value;
            OnPropertyChanged();
        }
    }

    private WorkspaceTabViewModel? _selectedTab;
    public WorkspaceTabViewModel? SelectedTab
    {
        get => _selectedTab;
        set
        {
            if (_selectedTab != null)
            {
                _selectedTab.PropertyChanged -= OnSelectedTabPropertyChanged;
            }

            _selectedTab = value;

            if (_selectedTab != null)
            {
                _selectedTab.PropertyChanged += OnSelectedTabPropertyChanged;
            }

            OnPropertyChanged();
            UpdateStatusText();
        }
    }

    private bool _isPropertiesPanelVisible = true;
    public bool IsPropertiesPanelVisible
    {
        get => _isPropertiesPanelVisible;
        set
        {
            _isPropertiesPanelVisible = value;
            OnPropertyChanged();
        }
    }

    private string _statusText = "Ready";
    public string StatusText
    {
        get => _statusText;
        set
        {
            _statusText = value;
            OnPropertyChanged();
        }
    }

    public ICommand ExitCommand { get; }
    public ICommand TogglePropertiesCommand { get; }
    public ICommand OpenTabCommand { get; }
    public ICommand CloseTabCommand { get; }

    public event EventHandler? RequestClose;

    public MainWindowViewModel()
    {
        ExitCommand = new RelayCommand(() => RequestClose?.Invoke(this, EventArgs.Empty));
        TogglePropertiesCommand = new RelayCommand(() => IsPropertiesPanelVisible = !IsPropertiesPanelVisible);
        OpenTabCommand = new RelayCommand(OpenSelectedNode);
        CloseTabCommand = new RelayCommand(CloseSelectedTab, () => SelectedTab != null);
        BuildPlaceholderTree();
    }

    private void BuildPlaceholderTree()
    {
        var root = new TreeNode
        {
            Name = "Root",
            Key = "root"
        };
        root.Children.Add(new TreeNode
        {
            Name = "Child1",
            Key = "child1"
        });
        root.Children.Add(new TreeNode
        {
            Name = "Child2",
            Key = "child2"
        });
        TreeItems.Add(root);
    }

    private void OpenSelectedNode()
    {
        if (SelectedNode == null)
        {
            return;
        }

        var existing = Tabs.FirstOrDefault(tab => tab.Key == SelectedNode.Key);
        if (existing != null)
        {
            SelectedTab = existing;
            return;
        }

        WorkspaceTabViewModel tab = null!;
        tab = new WorkspaceTabViewModel(SelectedNode.Key, SelectedNode.Name, () => CloseTab(tab));
        AddPlaceholderRows(tab, SelectedNode.Name);
        Tabs.Add(tab);
        SelectedTab = tab;
    }

    private void CloseSelectedTab()
    {
        if (SelectedTab != null)
        {
            CloseTab(SelectedTab);
        }
    }

    private void CloseTab(WorkspaceTabViewModel closing)
    {
        var index = Tabs.IndexOf(closing);
        if (index < 0)
        {
            return;
        }

        Tabs.Remove(closing);
        if (SelectedTab == closing)
        {
            SelectedTab = Tabs.Count == 0 ? null : Tabs[Math.Min(index, Tabs.Count - 1)];
        }
    }

    private static void AddPlaceholderRows(WorkspaceTabViewModel tab, string ownerName)
    {
        for (int i = 1; i <= 3; i++)
        {
            var row = new GridRow
            {
                TagName = $"{ownerName}_Tag{i}",
                TagType = "DINT",
                Value = i.ToString()
            };
            row.Properties.Add(new PropertyItem
            {
                Name = "TagName",
                Value = row.TagName
            });
            row.Properties.Add(new PropertyItem
            {
                Name = "TagType",
                Value = row.TagType
            });
            row.Properties.Add(new PropertyItem
            {
                Name = "Value",
                Value = row.Value
            });
            tab.Rows.Add(row);
        }
    }

    private void OnSelectedTabPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(WorkspaceTabViewModel.SelectedRow))
        {
            UpdateStatusText();
        }
    }

    private void UpdateStatusText()
    {
        if (SelectedTab == null)
        {
            StatusText = "Ready";
            return;
        }

        StatusText = SelectedTab.SelectedRow == null
            ? SelectedTab.Title
            : $"{SelectedTab.Title}: {SelectedTab.SelectedRow.TagName}";
    }
}
