using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Infrastructure.Adapters;

public class MyRepositoryAdapter : IMyRepository
{
    public Task SaveSelectedValueAsync(string value, CancellationToken cancellationToken = default)
        => throw new NotImplementedException("Sample repository adapter is not implemented by design.");
}
