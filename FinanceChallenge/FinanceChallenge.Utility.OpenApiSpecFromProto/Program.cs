using FinanceChallenge.Utility.OpenApiSpecFromProto;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddTransient<OpenApiSpecGenerator>();
builder.Services.AddHostedService<Worker>();

// builder.Services.AddOpenTelemetry()
//        .WithTracing(tracing => tracing.AddSource(Worker.ServiceName)); TODO: fix me

var host = builder.Build();
host.Run();