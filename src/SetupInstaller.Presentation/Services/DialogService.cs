using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Presentation.ViewModels;
using SetupInstaller.Presentation.Views;

namespace SetupInstaller.Presentation.Services;

public class DialogService : IDialogService
{
    private readonly IManualInputDialogViewModelFactory _manualInputDialogViewModelFactory;

    public DialogService(IManualInputDialogViewModelFactory manualInputDialogViewModelFactory)
    {
        _manualInputDialogViewModelFactory = manualInputDialogViewModelFactory;
    }

    public Task<ManualInputDialogResult?> ShowManualInputDialogAsync(
        ManualInputDialogRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var vm = _manualInputDialogViewModelFactory.Create(request);
        var window = new ManualInputDialogWindow(vm)
        {
            Owner = System.Windows.Application.Current?.MainWindow
        };

        var opened = window.ShowDialog() == true;
        return Task.FromResult(opened ? vm.ToResult() : null);
    }
}
