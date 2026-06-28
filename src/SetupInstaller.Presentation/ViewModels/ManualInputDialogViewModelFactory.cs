using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public class ManualInputDialogViewModelFactory : IManualInputDialogViewModelFactory
{
    public ManualInputDialogViewModel Create(ManualInputDialogRequest request) => new(request);
}
