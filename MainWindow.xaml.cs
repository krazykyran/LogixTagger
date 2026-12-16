using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LogixTagger;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var viewModel = new MainWindowViewModel();
        viewModel.RequestClose += (_, _) => Close();
        viewModel.PropertyChanged += ViewModel_PropertyChanged;
        DataContext = viewModel;
        UpdatePropertiesPane(viewModel.IsPropertiesPanelVisible);
    }

    private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.IsPropertiesPanelVisible) &&
            sender is MainWindowViewModel viewModel)
        {
            UpdatePropertiesPane(viewModel.IsPropertiesPanelVisible);
        }
    }

    private void UpdatePropertiesPane(bool isVisible)
    {
        if (isVisible)
        {
            PropertiesSplitterColumn.Width = new GridLength(6);
            PropertiesColumn.Width = new GridLength(240);
            PropertiesColumn.MinWidth = 100;
        }
        else
        {
            PropertiesSplitterColumn.Width = new GridLength(0);
            PropertiesColumn.MinWidth = 0;
            PropertiesColumn.Width = new GridLength(0);
        }
    }

    private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.SelectedNode = e.NewValue as TreeNode;
        }
    }

    private void TreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel &&
            viewModel.OpenTabCommand.CanExecute(null))
        {
            viewModel.OpenTabCommand.Execute(null);
        }
    }
}
