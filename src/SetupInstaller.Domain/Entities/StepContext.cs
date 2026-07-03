using SetupInstaller.Domain.Ports;

namespace SetupInstaller.Domain.Entities;

public sealed class StepContext : IReadContext, IWriteContext
{
    private readonly Dictionary<ContextKey, object?> _store = new();

    public T Get<T>(ContextKey<T> key)
    {
        if (!_store.TryGetValue(key, out var value))
            throw new InvalidOperationException($"Context value not assigned: {key.Name}");

        return (T)value!;
    }

    public bool Has<T>(ContextKey<T> key) => _store.ContainsKey(key);

    public bool Has(ContextKey key) => _store.ContainsKey(key);

    public void Set<T>(ContextKey<T> key, T value) => _store[key] = value;

    public void AddToList<T>(ContextKey<List<T>> key, T item)
    {
        if (!_store.TryGetValue(key, out var value))
        {
            value = new List<T>();
            _store[key] = value;
        }

        if (value is not List<T> list)
            throw new InvalidOperationException($"Context key '{key.Name}' does not contain a List<{typeof(T).Name}>.");

        list.Add(item);
    }
}
