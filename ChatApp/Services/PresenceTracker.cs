using System.Collections.Concurrent;

namespace ChatApp.Services;

public class PresenceTracker
{
    // userId -> connectionId set
    private readonly ConcurrentDictionary<string, HashSet<string>> _online = new(StringComparer.OrdinalIgnoreCase);

    public bool IsOnline(string userId) => _online.TryGetValue(userId, out var set) && set.Count > 0;

    public IReadOnlyCollection<string> OnlineUserIds => _online.Where(kv => kv.Value.Count > 0).Select(kv => kv.Key).ToArray();

    public void AddConnection(string userId, string connectionId)
    {
        _online.AddOrUpdate(userId,
            _ => new HashSet<string>(StringComparer.OrdinalIgnoreCase) { connectionId },
            (_, set) => { lock (set) set.Add(connectionId); return set; });
    }

    public bool RemoveConnection(string userId, string connectionId)
    {
        if (!_online.TryGetValue(userId, out var set)) return false;
        lock (set) set.Remove(connectionId);
        if (set.Count == 0) _online.TryRemove(userId, out _);
        return set.Count == 0; // true → son bağlantı qapandı
    }
}
