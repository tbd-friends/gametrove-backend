using aspire_service_defaults;
using authentication.Extensions;
using FastEndpoints;
using Microsoft.Extensions.Http.Resilience;
using TbdDevelop.GameTrove.GameApi;

var builder = WebApplication
    .CreateBuilder(args);

builder.AddServiceDefaults()
    .IncludeGamesApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.UseFastEndpoints();

await app.RunAsync();