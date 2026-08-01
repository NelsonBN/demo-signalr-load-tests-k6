using Microsoft.AspNetCore.SignalR;

namespace Demo.SignalR;

public interface IStream
{
    Task Message(string message);
}

public sealed class DemoHub(ILogger<DemoHub> logger) : Hub<IStream>
{
    private readonly ILogger<DemoHub> _logger = logger;

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.Message("Welcome to the HUB!!!");
        _logger.LogInformation("[{Date:HH:mm:ss.fff}][HUB][CONNECTED] ConnectionId: '{ConnectionId}'", DateTime.UtcNow, Context.ConnectionId);
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        if(exception is null)
        {
            _logger.LogInformation("[{Date:HH:mm:ss.fff}][HUB][DISCONNECTED] ConnectionId: '{ConnectionId}' disconnected", DateTime.UtcNow, Context.ConnectionId);
        }
        else
        {
            _logger.LogError(exception, "[{Date:HH:mm:ss.fff}][HUB][DISCONNECTED][ERROR] ConnectionId: '{ConnectionId}' disconnected > {Message}", DateTime.UtcNow, Context.ConnectionId, exception.Message);
        }

        return base.OnDisconnectedAsync(exception);
    }
}
