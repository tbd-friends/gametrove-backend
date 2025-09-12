using games_infrastructure_pricecharting_api;
using pricecharting.infrastructure;

namespace pricecharting.api;

public static class ModularExtensions
{
    public static TBuilder IncludePriceChartingApi<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.AddInfrastructure();
        builder.AddServiceInfrastructure();

        return builder;
    }
}