using integration_services;

namespace query.api;

public static class ModuleExtensions
{
    public static TBuilder IncludeQueryApi<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        builder.AddServiceInfrastructure();
        
        return builder;
    }
}