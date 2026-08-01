namespace Demo.NativeWebsockets;

public static class DemoEndpoint
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/demo", async (
            int duration, // duration in milliseconds
            string? connectionId,
            ConnectionManager connections,
            ILogger<Program> logger,
            IHostApplicationLifetime appLifetime,
            CancellationToken cancellationToken) =>
        {
            logger.LogInformation("[{Date:HH:mm:ss.fff}][ENDPOINT] Request received with duration: {Duration}ms and connectionId: '{ConnectionId}'", DateTime.UtcNow, duration, connectionId);

            var backgroundToken = appLifetime.ApplicationStopping;
            _ = Task.Run(async () =>
            {
                try
                {
                    var startTime = DateTime.UtcNow;
                    var counter = 1;

                    while (DateTime.UtcNow - startTime < TimeSpan.FromMilliseconds(duration) && !backgroundToken.IsCancellationRequested)
                    {
                        var message = $"Message {counter++}";
                        if (string.IsNullOrWhiteSpace(connectionId))
                        {
                            await connections.SendToAllAsync(message, backgroundToken);
                        }
                        else
                        {
                            await connections.SendToClientAsync(connectionId, message, backgroundToken);
                        }
                        logger.LogInformation("[{Date:HH:mm:ss.fff}][ENDPOINT] {Content}.", DateTime.UtcNow, message);

                        await Task.Delay(100, backgroundToken);
                    }

                    logger.LogInformation("[{Date:HH:mm:ss.fff}][ENDPOINT] Background stream completed!!!", DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "[{Date:HH:mm:ss.fff}][ENDPOINT] Background task error", DateTime.UtcNow);
                }
            }, backgroundToken);

            return Results.Ok("Welcome to the Endpoint!!!");
        });
    }
}
