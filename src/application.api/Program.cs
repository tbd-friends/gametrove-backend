using application.api.Infrastructure;
using aspire_service_defaults;
using authentication.Extensions;
using FastEndpoints;
using igdb_api;
using Microsoft.Extensions.Http.Resilience;
using pricecharting.api;
using query.api;
using shared_kernel.Contracts;
using TbdDevelop.GameTrove.GameApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults()
    .IncludeGamesApi()
    .IncludeIgdbApi()
    .IncludePriceChartingApi()
    .IncludeQueryApi();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddFastEndpoints();

builder.Services.ConfigureHttpClientDefaults(http =>
{
    http.AddStandardResilienceHandler(options =>
    {
        var timeoutStrategy = new HttpTimeoutStrategyOptions
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        options.AttemptTimeout = timeoutStrategy;
        options.TotalRequestTimeout = timeoutStrategy;
        options.CircuitBreaker.SamplingDuration = TimeSpan.FromMinutes(10);

        options.Retry.MaxRetryAttempts = 2;
    });
});

builder.Services.AddAuth0Authentication(builder.Configuration);

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AuthPolicy", policy =>
        policy.RequireAuthenticatedUser());

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseFastEndpoints();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

await app.RunAsync();