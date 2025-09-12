using aspire_service_defaults;
using query.api;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .IncludeQueryApi();

var app = builder.Build();

await app.RunAsync();