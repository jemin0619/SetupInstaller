using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface INetworkService
{
    Task<IEnumerable<NetworkSession>> GetNetworkSessionsAsync(string host, CancellationToken cancellationToken = default);
}
