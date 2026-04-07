namespace FinanceChallenge.API.Finance.Infrastructure;

using FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;
using FinanceChallenge.API.Finance.Infrastructure.Database;
using FinanceChallenge.API.Finance.Infrastructure.Services.BankService;
using FinanceChallenge.Infrastructure.Core.Implementations.Extentions;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
               .AddServices(configuration)
               .AddDbContextWithEnvDbConnectionString<AppDbContext>(configuration)
               .AddHealthChecks(configuration)
               .AddApplicationBasement(typeof(Application.DependencyInjection).Assembly);;
    }

    private static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BankServiceOptions>(configuration.GetSection("BankService"));
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<BankServiceOptions>>().Value);
        services.AddHttpClient<IBankService, BankService>();
        
        return services;
    }
}