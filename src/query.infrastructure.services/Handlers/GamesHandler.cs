using integration_services.Handlers.Models;
using Microsoft.Extensions.Logging;
using TbdDevelop.CDC.Extensions.Infrastructure.Publishing;

namespace integration_services.Handlers;

public class GamesHandler(ILogger<GamesHandler> logger) : ChangeHandler<Game>
{
    protected override Task HandleChangeAsync(Game data, CancellationToken cancellationToken)
    {
        logger.LogInformation("Game Change Received - {Name}", data.Name);

        return Task.CompletedTask;
    }
}