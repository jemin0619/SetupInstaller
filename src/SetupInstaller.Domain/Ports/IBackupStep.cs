using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface IBackupStep
{
    string StepName { get; }
    Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
