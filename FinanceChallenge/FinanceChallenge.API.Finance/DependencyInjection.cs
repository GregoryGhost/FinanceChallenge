namespace FinanceChallenge.API.Finance;

using TickerQ.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddGrpc();
        services.AddGrpcReflection();
        services.AddTickerQ();

        return services;
    }
}