namespace FinanceChallenge.API.Auth.Presentation;

using FinanceChallenge.Auth.Protos;
using FinanceChallenge.API.Auth.Presentation.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddGrpc().AddJsonTranscoding();
        services.AddGrpcReflection();
        services.AddSingleton<Mapper>();
        services.AddScoped<AuthenticationService>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}
