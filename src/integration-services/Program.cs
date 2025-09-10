// See https://aka.ms/new-console-template for more information
using integration_services.Handlers;
using integration_services.Infrastructure;
using integration_services.Infrastructure.Cdc;
using integration_services.Services;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder()
    .AddChangeMonitoring(configure =>
    {
        configure
            .RegisterHandler<GamesHandler>("dbo_Games")
            .RegisterHandler<PriceChartingSnapshotHandler>("dbo_PriceChartingSnapshot");
    });

builder.Services.AddScoped<CdcRepository>(_ =>
    new CdcRepository(builder.Configuration.GetConnectionString("gametrove-games")!));
builder.Services.AddScoped<CheckpointService>(_ =>
    new CheckpointService(builder.Configuration.GetConnectionString("gametrove-games")!));

builder.Services.AddScoped<SqlConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("gametrove-games")!));

var host = builder.Build();

await host.RunAsync();