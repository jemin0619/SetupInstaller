using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>
/// Stub network service that returns simulated network sessions.
/// In production, replace with actual controller API calls.
/// </summary>
public class NetworkServiceAdapter : INetworkService
{
    public Task<IEnumerable<NetworkSession>> GetNetworkSessionsAsync(string host, CancellationToken cancellationToken = default)
    {
        // Stub: Return simulated sessions.
        // In a real implementation, this would connect to the controller via SSH/API/WMI
        // and enumerate network interface configuration.
        var sessions = new List<NetworkSession>
        {
            new() { SessionName = "Session1", IPv4Address = "192.168.1.100", MacAddress = "00:11:22:33:44:55" },
            new() { SessionName = "Session2", IPv4Address = "10.0.0.1", MacAddress = "AA:BB:CC:DD:EE:FF" }
        };

        return Task.FromResult<IEnumerable<NetworkSession>>(sessions);
    }
}
