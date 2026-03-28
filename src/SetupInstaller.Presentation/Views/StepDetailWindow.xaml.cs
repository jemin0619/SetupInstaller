using System.Windows;
using SetupInstaller.Presentation.ViewModels;

namespace SetupInstaller.Presentation.Views;

public partial class StepDetailWindow : Window
{
    public StepDetailWindow(StepDetailViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
