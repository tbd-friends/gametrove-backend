using games_application;
using shared_kernel_infrastructure.Extensions;
using TbdDevelop.GameTrove.Games.Infrastructure;

namespace TbdDevelop.GameTrove.GameApi;

public static class ModularExtensions
{
    public static TBuilder IncludeGamesApi<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.AddInfrastructure();
        builder.AddApplication();
        builder.AddSecretStore();

        return builder;
    }
}