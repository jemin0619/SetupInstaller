using System.Net.NetworkInformation;
using System.Net.Sockets;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

/// <summary>
/// Enumerates local network adapters (as shown in ncpa.cpl) and returns
/// their name, MAC address, and primary IPv4 unicast address.
/// </summary>
/// <remarks>
/// The <paramref name="host"/> parameter is retained for interface compatibility
/// and future remote-host enumeration support, but the current implementation
/// reads the local machine's adapters only.
/// </remarks>
public class NetworkServiceAdapter : INetworkService
{
    public Task<IEnumerable<NetworkSession>> GetNetworkSessionsAsync(string host, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = new List<NetworkSession>();

        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (nic.OperationalStatus != OperationalStatus.Up)
                continue;

            if (nic.NetworkInterfaceType is NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel)
                continue;

            var props = nic.GetIPProperties();

            var ipv4 = props.UnicastAddresses
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                .Select(a => a.Address.ToString())
                .FirstOrDefault() ?? string.Empty;

            var mac = FormatMacAddress(nic.GetPhysicalAddress());

            result.Add(new NetworkSession
            {
                SessionName = nic.Name,
                IPv4Address = ipv4,
                MacAddress = mac
            });
        }

        return Task.FromResult<IEnumerable<NetworkSession>>(result);
    }

    private static string FormatMacAddress(PhysicalAddress physicalAddress)
    {
        var bytes = physicalAddress.GetAddressBytes();
        if (bytes.Length == 0) return string.Empty;
        return string.Join(":", bytes.Select(b => b.ToString("X2")));
    }
}
