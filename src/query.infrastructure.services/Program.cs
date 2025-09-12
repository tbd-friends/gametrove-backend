// See https://aka.ms/new-console-template for more information

using aspire_service_defaults;
using integration_services;
using integration_services.Handlers;
using Microsoft.Extensions.Hosting;
using TbdDevelop.CDC.Extensions;

var builder = Host.CreateApplicationBuilder()
    .AddServiceInfrastructure();

builder.AddServiceDefaults();

var host = builder.Build();

await host.RunAsync();