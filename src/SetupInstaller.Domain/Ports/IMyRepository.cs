namespace SetupInstaller.Domain.Ports;

public interface IMyRepository
{
    Task SaveSelectedValueAsync(string value, CancellationToken cancellationToken = default);
}
