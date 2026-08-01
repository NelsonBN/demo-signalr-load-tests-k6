using System.Collections.Concurrent;
using System.Net.WebSockets;

namespace Demo.NativeWebsockets;

public sealed class ConnectionManager
{
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();

    public void Add(string connectionId, WebSocket socket)
        => _connections[connectionId] = socket;

    public void Remove(string connectionId)
        => _connections.TryRemove(connectionId, out _);

    public Task SendToAllAsync(string message, CancellationToken cancellationToken = default)
        => Task.WhenAll(_connections.Values.Select(socket => SendAsync(socket, message, cancellationToken)));

    public Task SendToClientAsync(string connectionId, string message, CancellationToken cancellationToken = default)
        => _connections.TryGetValue(connectionId, out var socket)
            ? SendAsync(socket, message, cancellationToken)
            : Task.CompletedTask;

    private static Task SendAsync(WebSocket socket, string message, CancellationToken cancellationToken)
    {
        if (socket.State != WebSocketState.Open)
        {
            return Task.CompletedTask;
        }

        var bytes = new ArraySegment<byte>(System.Text.Encoding.UTF8.GetBytes(message));
        return socket.SendAsync(bytes, WebSocketMessageType.Text, endOfMessage: true, cancellationToken);
    }
}
