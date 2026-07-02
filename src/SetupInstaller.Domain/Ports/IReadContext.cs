using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface IReadContext
{
    T Get<T>(ContextKey<T> key);
    bool Has<T>(ContextKey<T> key);
    bool Has(ContextKey key);
}
