using System.Windows;
using SetupInstaller.Presentation.ViewModels;

namespace SetupInstaller.Presentation.Views;

public partial class SpecInputWindow : Window
{
    public SpecInputWindow(SpecInputViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (DataContext is SpecInputViewModel vm)
            vm.SelectedItem = e.NewValue as SpecItemViewModel;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
