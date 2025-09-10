using integration_services.Infrastructure;
using integration_services.Infrastructure.Cdc;
using integration_services.Infrastructure.Contracts;
using integration_services.Infrastructure.Publishing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace integration_services.Services;

public class ChangeMonitoringService(
    IServiceScopeFactory factory,
    IConfiguration configuration,
    ILogger<ChangeMonitoringService> logger) : BackgroundService
{
    private readonly IServiceProvider _serviceProvider = factory.CreateScope().ServiceProvider;

    private CdcRepository _repository = null!;
    private CheckpointService _checkpoint = null!;
    private IOptions<MonitoringOptions> _options = null!;
    private IChangePublisher _changePublisher = null!;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Initialize();

        await StartMonitoring(stoppingToken);
    }

    private async Task StartMonitoring(CancellationToken cancellationToken)
    {
        var toMonitor = _options.Value.Tables.Select(table =>
            new ChangeMonitor(table,
                configuration.GetConnectionString("gametrove-games")!,
                ProcessChangesAsync)).ToList();

        logger.LogInformation("{Count} monitors loaded", toMonitor.Count);

        var monitors =
            toMonitor.Select(monitor =>
                    Task.Run(() => monitor.StartMonitoringAsync(cancellationToken), cancellationToken))
                .ToList();

        logger.LogInformation("{Count} monitors started", monitors.Count);

        await Task.WhenAll(monitors);
    }

    private async Task<byte[]> ProcessChangesAsync(string tableName,
        byte[] currentMaxLsn,
        CancellationToken stoppingToken = default)
    {
        var fromLsn = await GetStartingLsn(tableName);

        var changes = (await _repository.GetChangesAsync(
            tableName,
            fromLsn,
            currentMaxLsn)).ToList();

        logger.LogDebug("Processing {TableName} for {FromLsn} to {CurrentMaxLsn}", tableName,
            fromLsn.AsReadableString(),
            currentMaxLsn.AsReadableString());

        foreach (var change in changes.Where(c => c.Operation != CdcOperation.UpdateBefore))
        {
            logger.LogDebug("Processing Change for {TableName} {Lsn}", tableName, change.Lsn.AsReadableString());

            await _changePublisher.PublishAsync(new EntityChange(
                    change.Operation.AsChangeOperation(),
                    change.Data.ToObject(),
                    tableName),
                stoppingToken);
        }

        await _checkpoint.SaveCheckpointAsync(tableName, currentMaxLsn);

        logger.LogDebug("Processed {Count} Changes", changes.Count);

        return currentMaxLsn;
    }

    private async Task<byte[]> GetStartingLsn(string tableName)
    {
        var checkpointLsn = await _checkpoint.GetLastCheckpointAsync(tableName);

        if (checkpointLsn != null)
        {
            return checkpointLsn;
        }

        var minLsn = await _repository.GetMinLsnAsync(tableName);

        return minLsn ?? new byte[10];
    }

    private void Initialize()
    {
        logger.LogInformation("Initializing Monitoring Service");

        _repository = _serviceProvider.GetRequiredService<CdcRepository>();
        _checkpoint = _serviceProvider.GetRequiredService<CheckpointService>();
        _options = _serviceProvider.GetRequiredService<IOptions<MonitoringOptions>>();
        _changePublisher = _serviceProvider.GetRequiredService<IChangePublisher>();
    }
}