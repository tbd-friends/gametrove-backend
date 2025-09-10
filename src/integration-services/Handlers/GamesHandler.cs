using integration_services.Handlers.Models;
using integration_services.Infrastructure.Publishing;
using Microsoft.Extensions.Logging;

namespace integration_services.Handlers;

public class GamesHandler(ILogger<GamesHandler> logger) : ChangeHandler<Game>
{
    protected override Task HandleChangeAsync(Game data, CancellationToken cancellationToken)
    {
        logger.LogInformation("Game Change Received - {Name}", data.Name);

        return Task.CompletedTask;
    }
}