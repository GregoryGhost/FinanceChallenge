namespace FinanceChallenge.API.Finance.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddGrpc();
        services.AddGrpcReflection();

        return services;
    }
}