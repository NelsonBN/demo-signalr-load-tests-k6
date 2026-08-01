using System.Net.WebSockets;

namespace Demo.NativeWebsockets;

public static class DemoWebSocket
{
    public static void MapDemoWebSocket(this WebApplication app, string pattern)
    {
        app.Map(pattern, async (
            HttpContext context,
            ConnectionManager connections,
            ILogger<Program> logger) =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            using var socket = await context.WebSockets.AcceptWebSocketAsync();

            var connectionId = Guid.NewGuid().ToString("N");
            connections.Add(connectionId, socket);

            await connections.SendToClientAsync(connectionId, $"Welcome to the WebSocket!!!|{connectionId}", context.RequestAborted);
            logger.LogInformation("[{Date:HH:mm:ss.fff}][WS][CONNECTED] ConnectionId: '{ConnectionId}'", DateTime.UtcNow, connectionId);

            var buffer = new byte[4 * 1024];
            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), context.RequestAborted);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, context.RequestAborted);
                        break;
                    }
                }

                logger.LogInformation("[{Date:HH:mm:ss.fff}][WS][DISCONNECTED] ConnectionId: '{ConnectionId}' disconnected", DateTime.UtcNow, connectionId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[{Date:HH:mm:ss.fff}][WS][DISCONNECTED][ERROR] ConnectionId: '{ConnectionId}' disconnected > {Message}", DateTime.UtcNow, connectionId, ex.Message);
            }
            finally
            {
                connections.Remove(connectionId);
            }
        });
    }
}
