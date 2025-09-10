using integration_services.Infrastructure.Publishing;
using integration_services.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace integration_services.Infrastructure;

public static class ApplicationBuilderExtensions
{
    public static TBuilder AddChangeMonitoring<TBuilder>(this TBuilder builder,
        Action<ChangeHandlingConfiguration>? configure = null)
        where TBuilder : IHostApplicationBuilder
    {
        builder.Services.Configure<MonitoringOptions>(builder.Configuration.GetSection("monitoring"));
        builder.Services.AddHostedService<ChangeMonitoringService>();

        if (configure == null)
        {
            return builder;
        }

        var configuration = new ChangeHandlingConfiguration(builder.Services);

        configure(configuration);

        return builder;
    }
}