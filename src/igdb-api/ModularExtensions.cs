using igdb_application;
using igdb_infrastructure_api;
using igdb_infrastructure;
using shared_kernel_infrastructure.Extensions;

namespace igdb_api;

public static class ModularExtensions
{
    public static TBuilder IncludeIgdbApi<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.AddApplication()
            .AddInfrastructure()
            .AddInfrastructureApi()
            .AddChannelEventBus();

        return builder;
    }
}