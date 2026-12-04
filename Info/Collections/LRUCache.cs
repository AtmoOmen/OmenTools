using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using StandardTimeManager = OmenTools.OmenService.StandardTimeManager;
using Timer = System.Threading.Timer;

namespace OmenTools.Info.Collections;

/// <summary>
///     基于最近最少使用策略淘汰的线程安全缓存。
/// </summary>
/// <typeparam name="TKey">缓存键类型。</typeparam>
/// <typeparam name="TValue">缓存值类型。</typeparam>
public class LRUCache<TKey, TValue> : IDisposable where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<CacheItem>> cache;
    private readonly LinkedList<CacheItem>                       lruList = [];
    private readonly Lock                                        gate    = new();

    private readonly TimeSpan  defaultExpiration;
    private readonly Timer?    cleanupTimer;
    private readonly TimeSpan? cleanupInterval;

    private bool isDisposed;

    private long totalRequests;
    private long cacheHits;

    /// <summary>
    ///     初始化缓存实例。
    /// </summary>
    /// <param name="inCapacity">缓存容量上限，超出后按最近最少使用顺序淘汰。</param>
    /// <param name="inDefaultExpiration">默认过期时长，未显式指定过期时长时使用。</param>
    /// <param name="inCleanupInterval">后台过期清理间隔，传入空值表示不创建后台清理定时器。</param>
    /// <param name="comparer">缓存键的比较器。</param>
    public LRUCache
    (
        int                      inCapacity,
        TimeSpan?                inDefaultExpiration = null,
        TimeSpan?                inCleanupInterval   = null,
        IEqualityComparer<TKey>? comparer            = null
    )
    {
        if (inCapacity <= 0)
            throw new ArgumentException("容量必须大于 0", nameof(inCapacity));

        Capacity          = inCapacity;
        defaultExpiration = inDefaultExpiration ?? TimeSpan.FromMinutes(30);
        cleanupInterval = inCleanupInterval is { } interval && interval > TimeSpan.Zero ?
                              interval :
                              null;
        cache = new(Capacity, comparer);

        if (cleanupInterval is { } effectiveInterval)
            cleanupTimer = new(CleanupExpiredItems, null, effectiveInterval, effectiveInterval);
    }

    /// <summary>
    ///     当前缓存条目数量。
    /// </summary>
    public int Count
    {
        get
        {
            lock (gate)
                return cache.Count;
        }
    }

    /// <summary>
    ///     缓存容量上限。
    /// </summary>
    public int Capacity { get; }

    /// <summary>
    ///     缓存命中率。
    /// </summary>
    public double HitRate
    {
        get
        {
            var requests = Interlocked.Read(ref totalRequests);

            return requests > 0 ?
                       (double)Interlocked.Read(ref cacheHits) / requests :
                       0;
        }
    }

    /// <summary>
    ///     累计读取次数。
    /// </summary>
    public long TotalRequests => Interlocked.Read(ref totalRequests);

    /// <summary>
    ///     累计命中次数。
    /// </summary>
    public long CacheHits => Interlocked.Read(ref cacheHits);

    /// <summary>
    ///     获取当前所有缓存条目的不可变快照。
    /// </summary>
    /// <returns>缓存条目的不可变列表。</returns>
    public ImmutableList<KeyValuePair<TKey, TValue>> GetItems() =>
        [.. GetSnapshotItems()];

    /// <summary>
    ///     获取当前所有缓存条目的数组快照，不进行过期判断。
    /// </summary>
    /// <returns>缓存条目的数组快照。</returns>
    public KeyValuePair<TKey, TValue>[] GetSnapshotItems()
    {
        lock (gate)
        {
            var snapshot = new KeyValuePair<TKey, TValue>[cache.Count];
            var index    = 0;

            foreach (var pair in cache)
                snapshot[index++] = new(pair.Key, pair.Value.Value.Value);

            return snapshot;
        }
    }

    /// <summary>
    ///     获取指定键的值，不存在时通过工厂方法创建并写入缓存。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="valueFactory">缓存未命中时的值工厂方法。</param>
    /// <returns>缓存值。</returns>
    public TValue GetOrAdd
    (
        TKey               key,
        Func<TKey, TValue> valueFactory
    ) =>
        GetOrAdd(key, valueFactory, defaultExpiration);

    /// <summary>
    ///     获取指定键的值，不存在时通过工厂方法创建并写入缓存。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="valueFactory">缓存未命中时的值工厂方法。</param>
    /// <param name="expiration">本次写入条目使用的过期时长。</param>
    /// <returns>缓存值。</returns>
    public TValue GetOrAdd
    (
        TKey               key,
        Func<TKey, TValue> valueFactory,
        TimeSpan           expiration
    )
    {
        Interlocked.Increment(ref totalRequests);

        lock (gate)
        {
            var now = StandardTimeManager.Instance().UTCNow;

            if (TryGetNodeValueNoLock(key, now, out var node, out var value))
            {
                MoveToFrontNoLock(node);
                Interlocked.Increment(ref cacheHits);

                return value;
            }

            value = valueFactory(key);
            AddNewNoLock(key, value, now.Add(expiration), false);

            return value;
        }
    }

    /// <summary>
    ///     获取指定键的值，不存在时通过工厂方法创建并写入永久缓存条目。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="valueFactory">缓存未命中时的值工厂方法。</param>
    /// <returns>缓存值。</returns>
    public TValue GetOrAddPermanent
    (
        TKey               key,
        Func<TKey, TValue> valueFactory
    )
    {
        Interlocked.Increment(ref totalRequests);

        lock (gate)
        {
            var now = StandardTimeManager.Instance().UTCNow;

            if (TryGetNodeValueNoLock(key, now, out var node, out var value))
            {
                MoveToFrontNoLock(node);
                Interlocked.Increment(ref cacheHits);

                return value;
            }

            value = valueFactory(key);
            AddNewNoLock(key, value, DateTime.MaxValue, true);

            return value;
        }
    }

    /// <summary>
    ///     尝试获取指定键的值。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="value">命中时输出缓存值。</param>
    /// <returns>是否命中未过期的缓存条目。</returns>
    public bool TryGet
    (
        TKey                              key,
        [MaybeNullWhen(false)] out TValue value
    )
    {
        Interlocked.Increment(ref totalRequests);

        lock (gate)
        {
            if (!TryGetNodeValueNoLock(key, StandardTimeManager.Instance().UTCNow, out var node, out value))
                return false;

            MoveToFrontNoLock(node);
            Interlocked.Increment(ref cacheHits);

            return true;
        }
    }

    /// <summary>
    ///     尝试读取指定键的值，不更新最近使用顺序，也不计入命中统计。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="value">命中时输出缓存值。</param>
    /// <returns>是否命中未过期的缓存条目。</returns>
    public bool TryPeek
    (
        TKey                              key,
        [MaybeNullWhen(false)] out TValue value
    )
    {
        lock (gate)
            return TryGetNodeValueNoLock(key, StandardTimeManager.Instance().UTCNow, out _, out value);
    }

    /// <summary>
    ///     更新已存在缓存条目的值。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="newValue">新的缓存值。</param>
    /// <param name="expiration">新的过期时长，传入空值表示沿用默认过期时长。</param>
    /// <param name="isPermanent">是否标记为永久条目，传入空值表示沿用原有标记。</param>
    /// <returns>是否存在并成功更新。</returns>
    public bool TryUpdate
    (
        TKey      key,
        TValue    newValue,
        TimeSpan? expiration  = null,
        bool?     isPermanent = null
    )
    {
        lock (gate)
        {
            if (!cache.TryGetValue(key, out var node))
                return false;

            var permanent = isPermanent ?? node.Value.IsPermanent;
            var expiresAt = permanent ?
                                DateTime.MaxValue :
                                StandardTimeManager.Instance().UTCNow.Add(expiration ?? defaultExpiration);

            node.Value = new(key, newValue, expiresAt, permanent);
            MoveToFrontNoLock(node);

            return true;
        }
    }

    /// <summary>
    ///     写入或更新指定键的缓存条目。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="value">缓存值。</param>
    /// <param name="expiration">过期时长，传入空值表示沿用默认过期时长。</param>
    /// <param name="isPermanent">是否标记为永久条目。</param>
    public void AddOrUpdate
    (
        TKey      key,
        TValue    value,
        TimeSpan? expiration  = null,
        bool      isPermanent = false
    )
    {
        lock (gate)
        {
            var expiresAt = isPermanent ?
                                DateTime.MaxValue :
                                StandardTimeManager.Instance().UTCNow.Add(expiration ?? defaultExpiration);

            if (cache.TryGetValue(key, out var node))
            {
                node.Value = new(key, value, expiresAt, isPermanent);
                MoveToFrontNoLock(node);

                return;
            }

            AddNewNoLock(key, value, expiresAt, isPermanent);
        }
    }

    /// <summary>
    ///     尝试移除指定键的缓存条目。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="value">移除成功时输出被移除的值。</param>
    /// <returns>是否存在并成功移除。</returns>
    public bool TryRemove
    (
        TKey                              key,
        [MaybeNullWhen(false)] out TValue value
    )
    {
        lock (gate)
        {
            if (!cache.TryGetValue(key, out var node))
            {
                value = default;
                return false;
            }

            value = node.Value.Value;
            RemoveNodeNoLock(node);

            return true;
        }
    }

    /// <summary>
    ///     尝试移除指定键的缓存条目。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <returns>是否存在并成功移除。</returns>
    public bool TryRemove
    (
        TKey key
    )
    {
        lock (gate)
        {
            if (!cache.TryGetValue(key, out var node))
                return false;

            RemoveNodeNoLock(node);

            return true;
        }
    }

    /// <summary>
    ///     清空非永久缓存条目，保留所有永久条目。
    /// </summary>
    public void Clear()
    {
        lock (gate)
        {
            if (cache.Count == 0)
            {
                ResetStats();
                return;
            }

            var permanentItems = new List<CacheItem>();

            foreach (var item in lruList)
            {
                if (item.IsPermanent)
                    permanentItems.Add(item);
            }

            cache.Clear();
            lruList.Clear();

            foreach (var item in permanentItems)
            {
                var node = lruList.AddFirst(item);
                cache.Add(item.Key, node);
            }

            ResetStats();
        }
    }

    /// <summary>
    ///     清空缓存条目。
    /// </summary>
    /// <param name="includePermanentItems">是否连同永久条目一并清除。</param>
    public void ClearAll
    (
        bool includePermanentItems = false
    )
    {
        if (includePermanentItems)
        {
            lock (gate)
            {
                cache.Clear();
                lruList.Clear();
                ResetStats();
            }

            return;
        }

        Clear();
    }

    /// <summary>
    ///     批量移除指定键的缓存条目。
    /// </summary>
    /// <param name="keys">待移除的缓存键集合。</param>
    public void RemoveAll
    (
        IEnumerable<TKey> keys
    )
    {
        lock (gate)
        {
            foreach (var key in keys)
            {
                if (cache.TryGetValue(key, out var node))
                    RemoveNodeNoLock(node);
            }
        }
    }

    /// <summary>
    ///     移除所有满足条件的缓存条目。
    /// </summary>
    /// <param name="predicate">判定条件，返回真表示移除该条目。</param>
    /// <returns>被移除的条目数量。</returns>
    public int RemoveWhere
    (
        Func<TKey, bool> predicate
    )
    {
        ArgumentNullException.ThrowIfNull(predicate);

        lock (gate)
        {
            var removedCount = 0;
            var node         = lruList.First;

            while (node != null)
            {
                var next = node.Next;

                if (predicate(node.Value.Key))
                {
                    RemoveNodeNoLock(node);
                    removedCount++;
                }

                node = next;
            }

            return removedCount;
        }
    }

    /// <summary>
    ///     主动清理所有已过期的非永久缓存条目。
    /// </summary>
    /// <returns>被清理的条目数量。</returns>
    public int CleanupExpired()
    {
        lock (gate)
        {
            var now          = StandardTimeManager.Instance().UTCNow;
            var removedCount = 0;
            var node         = lruList.Last;

            while (node != null)
            {
                var previous = node.Previous;

                if (!node.Value.IsPermanent &&
                    node.Value.ExpirationTime < now)
                {
                    RemoveNodeNoLock(node);
                    removedCount++;
                }

                node = previous;
            }

            return removedCount;
        }
    }

    /// <summary>
    ///     批量写入或更新缓存条目。
    /// </summary>
    /// <param name="items">待写入的缓存条目集合。</param>
    /// <param name="expiration">过期时长，传入空值表示沿用默认过期时长。</param>
    /// <param name="isPermanent">是否标记为永久条目。</param>
    public void AddOrUpdateAll
    (
        IEnumerable<KeyValuePair<TKey, TValue>> items,
        TimeSpan?                               expiration  = null,
        bool                                    isPermanent = false
    )
    {
        lock (gate)
        {
            var now = StandardTimeManager.Instance().UTCNow;
            var expiresAt = isPermanent ?
                                DateTime.MaxValue :
                                now.Add(expiration ?? defaultExpiration);

            foreach (var item in items)
            {
                if (cache.TryGetValue(item.Key, out var node))
                {
                    node.Value = new(item.Key, item.Value, expiresAt, isPermanent);
                    MoveToFrontNoLock(node);
                    continue;
                }

                AddNewNoLock(item.Key, item.Value, expiresAt, isPermanent);
            }
        }
    }

    /// <summary>
    ///     写入或更新永久缓存条目。
    /// </summary>
    /// <param name="key">缓存键。</param>
    /// <param name="value">缓存值。</param>
    public void AddOrUpdatePermanent
    (
        TKey   key,
        TValue value
    )
    {
        lock (gate)
        {
            if (cache.TryGetValue(key, out var node))
            {
                node.Value = new(key, value, DateTime.MaxValue, true);
                MoveToFrontNoLock(node);

                return;
            }

            AddNewNoLock(key, value, DateTime.MaxValue, true);
        }
    }

    /// <summary>
    ///     重置命中统计。
    /// </summary>
    public void ResetStats()
    {
        Interlocked.Exchange(ref totalRequests, 0);
        Interlocked.Exchange(ref cacheHits,     0);
    }

    /// <summary>
    ///     释放缓存实例及其占用的后台资源。
    /// </summary>
    public void Dispose()
    {
        if (isDisposed)
            return;

        isDisposed = true;

        lock (gate)
        {
            cache.Clear();
            lruList.Clear();
        }

        cleanupTimer?.Dispose();
        ResetStats();
        GC.SuppressFinalize(this);
    }

    private bool TryGetNodeValueNoLock
    (
        TKey                                                  key,
        DateTime                                              utcNow,
        [NotNullWhen(true)] out    LinkedListNode<CacheItem>? node,
        [MaybeNullWhen(false)] out TValue                     value
    )
    {
        if (!cache.TryGetValue(key, out node))
        {
            value = default;
            return false;
        }

        if (!node.Value.IsPermanent &&
            utcNow > node.Value.ExpirationTime)
        {
            RemoveNodeNoLock(node);
            value = default;
            return false;
        }

        value = node.Value.Value;

        return true;
    }

    private void AddNewNoLock
    (
        TKey     key,
        TValue   value,
        DateTime expirationTime,
        bool     isPermanent
    )
    {
        if (cache.Count >= Capacity)
            RemoveOldestNoLock();

        var node = lruList.AddFirst(new CacheItem(key, value, expirationTime, isPermanent));
        cache[key] = node;
    }

    private void RemoveNodeNoLock
    (
        LinkedListNode<CacheItem> node
    )
    {
        lruList.Remove(node);
        cache.Remove(node.Value.Key);
    }

    private void MoveToFrontNoLock
    (
        LinkedListNode<CacheItem> node
    )
    {
        if (ReferenceEquals(lruList.First, node))
            return;

        lruList.Remove(node);
        lruList.AddFirst(node);
    }

    private void RemoveOldestNoLock()
    {
        var node = lruList.Last;

        while (node is { Value.IsPermanent: true })
            node = node.Previous;

        if (node != null)
        {
            RemoveNodeNoLock(node);
            return;
        }

        if (lruList.Last != null)
            RemoveNodeNoLock(lruList.Last);
    }

    private void CleanupExpiredItems
    (
        object? state
    )
    {
        if (isDisposed)
            return;

        try
        {
            CleanupExpired();
        }
        catch (ObjectDisposedException)
        {
            // ignored
        }
        catch (Exception)
        {
            // ignored
        }
    }

    private readonly record struct CacheItem
    (
        TKey     Key,
        TValue   Value,
        DateTime ExpirationTime,
        bool     IsPermanent = false
    );
}
