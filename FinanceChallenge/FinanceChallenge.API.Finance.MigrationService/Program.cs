using FinanceChallenge.API.Finance.Domain;
using FinanceChallenge.API.Finance.Infrastructure.Database;
using FinanceChallenge.API.Finance.MigrationService;
using FinanceChallenge.Core;
using FinanceChallenge.Core.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

// builder.Services.AddOpenTelemetry()
//        .WithTracing(tracing => tracing.AddSource(Worker.ServiceName)); TODO: fix me
builder.Services.AddDbContextWithEnvDbConnectionString<AppDbContext>(builder.Configuration);

var host = builder.Build();
host.Run();