using aspire_service_defaults;

var builder = WebApplication
    .CreateBuilder(args);

builder.AddServiceDefaults();

var app = builder.Build();

await app.RunAsync();