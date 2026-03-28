using System.Net.NetworkInformation;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

public class PingServiceAdapter : IPingService
{
    public async Task<bool> PingAsync(string host, string? password = null, CancellationToken cancellationToken = default)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(host, 3000);
            return reply.Status == IPStatus.Success;
        }
        catch
        {
            return false;
        }
    }
}
