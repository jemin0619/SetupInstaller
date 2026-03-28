using FluentAssertions;
using SetupInstaller.Infrastructure.Adapters;

namespace SetupInstaller.Tests.Infrastructure;

public class NetworkServiceAdapterTests
{
    [Fact]
    public async Task GetNetworkSessionsAsync_ReturnsNonNullResult()
    {
        var adapter = new NetworkServiceAdapter();

        var sessions = await adapter.GetNetworkSessionsAsync("localhost");

        sessions.Should().NotBeNull();
    }

    [Fact]
    public async Task GetNetworkSessionsAsync_EachSession_HasNonEmptyName()
    {
        var adapter = new NetworkServiceAdapter();

        var sessions = (await adapter.GetNetworkSessionsAsync("localhost")).ToList();

        foreach (var session in sessions)
            session.SessionName.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetNetworkSessionsAsync_MacAddress_IsFormattedCorrectly()
    {
        var adapter = new NetworkServiceAdapter();

        var sessions = (await adapter.GetNetworkSessionsAsync("localhost")).ToList();

        foreach (var session in sessions)
        {
            if (string.IsNullOrEmpty(session.MacAddress))
                continue;

            // Expect format XX:XX:XX:XX:XX:XX
            var parts = session.MacAddress.Split(':');
            parts.Should().HaveCount(6, because: $"MAC '{session.MacAddress}' should have 6 octets");
            foreach (var part in parts)
                part.Should().MatchRegex("^[0-9A-F]{2}$",
                    because: $"each octet in '{session.MacAddress}' should be two uppercase hex digits");
        }
    }

    [Fact]
    public async Task GetNetworkSessionsAsync_Cancellation_ThrowsOperationCanceledException()
    {
        var adapter = new NetworkServiceAdapter();
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Func<Task> act = async () => await adapter.GetNetworkSessionsAsync("localhost", cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
