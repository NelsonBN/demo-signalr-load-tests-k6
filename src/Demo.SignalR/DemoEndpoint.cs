using Microsoft.AspNetCore.SignalR;

namespace Demo.SignalR;

public static class DemoEndpoint
{
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/demo", async (
            int duration, // duration in milliseconds
            string? connectionId,
            IHubContext<DemoHub, IStream> hub,
            ILogger<Program> logger,
            IHostApplicationLifetime appLifetime,
            CancellationToken cancellationToken) =>
        {
            logger.LogInformation("[{Date:HH:mm:ss.fff}][DEMO ENDPOINT] Request received with duration: {Duration}ms and connectionId: '{ConnectionId}'", DateTime.UtcNow, duration, connectionId);

            var backgroundToken = appLifetime.ApplicationStopping;
            _ = Task.Run(async () =>
            {
                try
                {
                    var startTime = DateTime.UtcNow;

                    var counter = 1;

                    while (DateTime.UtcNow - startTime < TimeSpan.FromMilliseconds(duration) && !backgroundToken.IsCancellationRequested)
                    {
                        var message = new Message($"Message {counter++}");
                        if (string.IsNullOrWhiteSpace(connectionId))
                        {
                            await hub.Clients.All.Message(message);
                        }
                        else
                        {
                            await hub.Clients.Client(connectionId).Message(message);
                        }
                        logger.LogInformation("[{Date:HH:mm:ss.fff}][DEMO ENDPOINT] {Content}.", message.GeneratedAt, message.Content);

                        await Task.Delay(100, backgroundToken);
                    }

                    logger.LogInformation("[{Date:HH:mm:ss.fff}][DEMO ENDPOINT] Background stream completed!!!", DateTime.UtcNow);

                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "[{Date:HH:mm:ss.fff}][DEMO ENDPOINT] Background task error", DateTime.UtcNow);
                }
            }, backgroundToken);

            return Results.Ok(new
            {
                Content = "Pong!!!",
                GeneratedAt = DateTime.UtcNow
            });
        });
    }
}
