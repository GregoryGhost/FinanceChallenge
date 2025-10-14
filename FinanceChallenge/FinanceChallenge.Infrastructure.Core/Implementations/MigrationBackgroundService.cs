namespace FinanceChallenge.Infrastructure.Core.Implementations;

using System.Diagnostics;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class MigrationBackgroundService(IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime, string serviceName) : BackgroundService
{
    private readonly ActivitySource _activitySource = new(serviceName);
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        using var activity = _activitySource.StartActivity("Migrating database", ActivityKind.Client);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();

            await RunMigrationAsync(dbContext, cancellationToken);
        }
        // ReSharper disable once RedundantCatchClause
        catch (Exception ex)
        {
            // activity?.AddException(ex); TODO: fix it
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }

    private static async Task RunMigrationAsync(DbContext dbContext, CancellationToken cancellationToken)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            async () =>
            {
                // Run migration in a transaction to avoid partial migration if it fails.
                await dbContext.Database.MigrateAsync(cancellationToken);
            });
    }
}