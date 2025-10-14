namespace FinanceChallenge.API.Finance.MigrationService;

using FinanceChallenge.Infrastructure.Core;
using FinanceChallenge.Infrastructure.Core.Implementations;

public class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime) : MigrationBackgroundService(serviceProvider, hostApplicationLifetime, ServiceName)
{
    public static readonly string ServiceName  =
        typeof(AppDbContextFactory).Assembly.GetName().Name ?? throw new InvalidOperationException();
}
