namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using System.Diagnostics;

public class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime,
    string serviceName) : BackgroundService
{
    private readonly ActivitySource _activitySource = new(serviceName);

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity("Generating some OpenAPI spec files from some proto API files", ActivityKind.Client);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var specGenerator = scope.ServiceProvider.GetRequiredService<OpenApiSpecGenerator>();

            specGenerator.GenerateOpenApiSpecFile();
        }
        // ReSharper disable once RedundantCatchClause
        catch (Exception ex)
        {
            // activity?.AddException(ex); TODO: fix it
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }
}