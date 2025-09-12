using integration_services.Handlers;
using Microsoft.Extensions.Hosting;
using TbdDevelop.CDC.Extensions;

namespace integration_services;

public static class ApplicationHostBuilderExtensions
{
    public static TBuilder AddServiceInfrastructure<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.AddChangeMonitoring(configure =>
        {
            configure
                .RegisterHandler<GamesHandler>("dbo_Games")
                .RegisterHandler<PriceChartingSnapshotHandler>("dbo_PriceChartingSnapshot");
        });
        
        return builder;
    }
}