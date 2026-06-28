using System.Windows;
using SetupInstaller.Presentation.ViewModels;

namespace SetupInstaller.Presentation.Views;

public partial class ManualInputDialogWindow : Window
{
    public ManualInputDialogWindow(ManualInputDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
