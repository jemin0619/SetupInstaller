using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface IStep
{
    string Name { get; }
    IReadOnlyCollection<ContextKey> Requires { get; }
    IReadOnlyCollection<ContextKey> Produces { get; }
    Task ExecuteAsync(IReadContext read, IWriteContext write, CancellationToken cancellationToken = default);
}
