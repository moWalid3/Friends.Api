namespace Friends.Api.Services;

public class PresenceTracker
{
    private readonly object _lock = new();
    private readonly Dictionary<string, HashSet<string>> _connections = new();

    public bool AddConnection(string memberId, string connectionId)
    {
        lock (_lock)
        {
            if (!_connections.TryGetValue(memberId, out var connections))
            {
                connections = [];
                _connections.Add(memberId, connections);
            }

            var wasOffline = connections.Count == 0;
            connections.Add(connectionId);
            return wasOffline;
        }
    }

    public bool RemoveConnection(string memberId, string connectionId)
    {
        lock (_lock)
        {
            if (!_connections.TryGetValue(memberId, out var connections))
            {
                return false;
            }

            connections.Remove(connectionId);
            if (connections.Count > 0)
            {
                return false;
            }

            _connections.Remove(memberId);
            return true;
        }
    }

    public IReadOnlyList<string> GetOnlineMembers()
    {
        lock (_lock)
        {
            return _connections.Keys.ToList();
        }
    }
}
