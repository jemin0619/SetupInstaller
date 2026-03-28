using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface ICheckStep
{
    string StepName { get; }
    Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
