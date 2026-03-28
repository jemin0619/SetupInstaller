namespace SetupInstaller.Domain.Ports;

public interface IPingService
{
    Task<bool> PingAsync(string host, string? password = null, CancellationToken cancellationToken = default);
}
