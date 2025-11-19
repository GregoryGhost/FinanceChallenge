using System;
using System.IO.Abstractions;
using FinanceChallenge.Utility.OpenApiSpecFromProto;

try
{
    var builder = Host.CreateApplicationBuilder(args);
    builder.Services.AddSingleton<IFileSystem, FileSystem>();
    builder.Services.AddSingleton<IEnvironmentVariableProvider, EnvironmentVariableProvider>();
    builder.Services.AddSingleton<ICommandRunner, CliWrapCommandRunner>();
    builder.Services.AddTransient<OpenApiSpecGenerator>();
    builder.Services.AddHostedService<Worker>();

    // builder.Services.AddOpenTelemetry()
    //        .WithTracing(tracing => tracing.AddSource(Worker.ServiceName)); TODO: fix me

    var host = builder.Build();
    host.Run();
    Environment.Exit(0);
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex);
    Environment.Exit(1);
}