namespace FinanceChallenge.API.Finance.CurrencySyncJob;

using TickerQ.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddTickerQ();

        return services;
    }
}