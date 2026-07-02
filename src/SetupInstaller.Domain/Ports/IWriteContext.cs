using SetupInstaller.Domain.Entities;

namespace SetupInstaller.Domain.Ports;

public interface IWriteContext
{
    void Set<T>(ContextKey<T> key, T value);
    void AddToList<T>(ContextKey<List<T>> key, T item);
}
