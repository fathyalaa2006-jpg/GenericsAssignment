using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsAssignment
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private sealed class CacheEntry
        {
            public TValue Value { get; init; } = default!;
            public DateTimeOffset? ExpiresAt { get; init; }
            public bool IsExpired => ExpiresAt.HasValue && DateTimeOffset.UtcNow >= ExpiresAt.Value;
        }

        private readonly Dictionary<TKey, CacheEntry> _store = new();

        public void Add(TKey key, TValue value, TimeSpan? ttl = null)
        {
            DateTimeOffset? expiresAt = ttl.HasValue ? DateTimeOffset.UtcNow.Add(ttl.Value) : null;
            _store[key] = new CacheEntry { Value = value, ExpiresAt = expiresAt };
        }

        public bool TryGet(TKey key, out TValue? value)
        {
            if (_store.TryGetValue(key, out var entry))
            {
                if (!entry.IsExpired)
                {
                    value = entry.Value;
                    return true;
                }
                _store.Remove(key);
            }

            value = default;
            return false;
        }

        public TValue? Get(TKey key) => TryGet(key, out var value) ? value : default;

        public bool Remove(TKey key) => _store.Remove(key);

        public bool Contains(TKey key)
        {
            if (!_store.TryGetValue(key, out var entry))
                return false;

            if (entry.IsExpired)
            {
                _store.Remove(key);
                return false;
            }

            return true;
        }
    }
}
