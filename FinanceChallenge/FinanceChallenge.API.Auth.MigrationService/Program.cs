using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.MigrationService;
using FinanceChallenge.Core;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddOpenTelemetry()
       .WithTracing(tracing => tracing.AddSource(Worker.ServiceName));
builder.AddDbContextWithEnvDbConnectionString<AppDbContext>();

var host = builder.Build();
host.Run();
