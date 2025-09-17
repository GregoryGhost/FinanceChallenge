namespace FinanceChallenge.API.Finance.MigrationService;

using FinanceChallenge.Core;

public class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime) : MigrationBackgroundService(serviceProvider, hostApplicationLifetime, ServiceName)
{
    public static readonly string ServiceName  =
        typeof(AppDbContextFactory).Assembly.GetName().Name ?? throw new InvalidOperationException();
}
