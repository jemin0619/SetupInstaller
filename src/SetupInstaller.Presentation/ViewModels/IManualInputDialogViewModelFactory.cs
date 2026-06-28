using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Presentation.ViewModels;

public interface IManualInputDialogViewModelFactory
{
    ManualInputDialogViewModel Create(ManualInputDialogRequest request);
}
