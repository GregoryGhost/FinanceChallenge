using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Infrastructure.Database;
using FinanceChallenge.API.Auth.MigrationService;
using FinanceChallenge.Infrastructure.Core;
using FinanceChallenge.Infrastructure.Core.Implementations;
using FinanceChallenge.Infrastructure.Core.Implementations.Extentions;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

// builder.Services.AddOpenTelemetry()
//        .WithTracing(tracing => tracing.AddSource(Worker.ServiceName));TODO: fix me
builder.Services.AddDbContextWithEnvDbConnectionString<AppDbContext>(builder.Configuration,
    options => options.MigrationsAssembly(typeof(Program).Assembly.GetName().Name));

var host = builder.Build();
host.Run();
