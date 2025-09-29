namespace FinanceChallenge.API.Auth;

using FinanceChallenge.API.Auth.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddGrpc().AddJsonTranscoding();
        services.AddGrpcReflection();
        services.AddSingleton<Mapper>();

        return services;
    }
}