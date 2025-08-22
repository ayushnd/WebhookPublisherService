using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebhookPublisherService.Data;
using WebhookPublisherService.Repositories;
using WebhookPublisherService.Services;
using WebhookPublisherService.Settings;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

var apiSettings = new ApiSettings();
builder.Configuration.GetSection("Api").Bind(apiSettings);
builder.Services.AddSingleton(apiSettings);

builder.Services.AddSingleton<IDataContext, DataContext>();
builder.Services.AddSingleton<IRecordsRepository, RecordsRepository>();
builder.Services.AddHttpClient<WebhookWorker>();
builder.Services.AddHostedService<WebhookWorker>();

// Reduce default noise from Microsoft/System logs
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.SingleLine = true;
    options.TimestampFormat = "HH:mm:ss ";
});
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);

var host = builder.Build();
await host.RunAsync();
