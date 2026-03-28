using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface ICheckStep
{
    string StepName { get; }
    string GetDescription(AppSettings settings);
    Task<StepResult> ExecuteAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
