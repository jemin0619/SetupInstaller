using System.Windows;
using SetupInstaller.Presentation.ViewModels;

namespace SetupInstaller.Presentation;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
