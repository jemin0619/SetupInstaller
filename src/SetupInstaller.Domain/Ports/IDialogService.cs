using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface IDialogService
{
    Task<ManualInputDialogResult?> ShowManualInputDialogAsync(
        ManualInputDialogRequest request,
        CancellationToken cancellationToken = default);
}
