using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Infrastructure.Database;
using FinanceChallenge.API.Auth.MigrationService;
using FinanceChallenge.Core;
using FinanceChallenge.Core.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

// builder.Services.AddOpenTelemetry()
//        .WithTracing(tracing => tracing.AddSource(Worker.ServiceName));TODO: fix me
builder.Services.AddDbContextWithEnvDbConnectionString<AppDbContext>(builder.Configuration);

var host = builder.Build();
host.Run();
