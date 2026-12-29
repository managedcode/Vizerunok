using System.Collections.Concurrent;

namespace ManagedCode.Vizerunok.Drawing;

// Cache reusable geometry and colour calculations, never names or whole pictures.
// Eviction affects cost only. A slider or many different brands cannot grow it indefinitely.
internal sealed class Cache<TKey, TValue>(int capacity) where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, TValue> _items = new();

    internal TValue Get(TKey key, Func<TKey, TValue> create) =>
        Get(key, create, static (k, factory) => factory(k));

    internal TValue Get<TState>(TKey key, TState state, Func<TKey, TState, TValue> create)
    {
        if (_items.TryGetValue(key, out var value)) return value;
        if (_items.Count >= capacity) _items.Clear();
        return _items.GetOrAdd(key, create, state);
    }
}
