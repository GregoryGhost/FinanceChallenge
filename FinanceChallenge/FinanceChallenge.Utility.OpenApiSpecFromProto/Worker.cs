namespace FinanceChallenge.Utility.OpenApiSpecFromProto;

using System.Diagnostics;

public class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    private static readonly string ServiceName  =
        typeof(Program).Assembly.GetName().Name ?? throw new InvalidOperationException();
    private readonly ActivitySource _activitySource = new(ServiceName);

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity("Generating some OpenAPI spec files from some proto API files", ActivityKind.Client);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var specGenerator = scope.ServiceProvider.GetRequiredService<OpenApiSpecGenerator>();
            await specGenerator.GenerateOpenApiSpecFileAsync(cancellationToken).ConfigureAwait(false);
        }
        // ReSharper disable once RedundantCatchClause
        catch (Exception)
        {
            // activity?.AddException(ex); TODO: fix it
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }
}