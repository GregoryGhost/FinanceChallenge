namespace FinanceChallenge.API.Finance.Infrastructure;

using FinanceChallenge.API.Finance.Infrastructure.Database;
using FinanceChallenge.Infrastructure.Core.Implementations.Extentions;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
               .AddServices()
               .AddDbContextWithEnvDbConnectionString<AppDbContext>(configuration)
               .AddHealthChecks(configuration)
               .AddApplicationBasement();;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        return services;
    }
}