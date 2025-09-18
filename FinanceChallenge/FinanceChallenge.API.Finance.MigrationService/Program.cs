using FinanceChallenge.API.Finance.Domain;
using FinanceChallenge.API.Finance.MigrationService;
using FinanceChallenge.Core;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddOpenTelemetry()
       .WithTracing(tracing => tracing.AddSource(Worker.ServiceName));
builder.AddDbContextWithEnvDbConnectionString<AppDbContext>();

var host = builder.Build();
host.Run();