using integration_services.Handlers.Models;
using integration_services.Infrastructure.Publishing;
using Microsoft.Extensions.Logging;

namespace integration_services.Handlers;

public class PriceChartingSnapshotHandler(ILogger<PriceChartingSnapshotHandler> logger)
    : ChangeHandler<PriceChartingSnapshot>
{
    protected override Task HandleChangeAsync(PriceChartingSnapshot data, CancellationToken cancellationToken)
    {
        logger.LogInformation("Received {Name} for {ConsoleName}", data.Name, data.ConsoleName);

        return Task.CompletedTask;
    }
}