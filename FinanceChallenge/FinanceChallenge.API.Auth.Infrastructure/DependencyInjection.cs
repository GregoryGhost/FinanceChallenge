namespace FinanceChallenge.API.Auth.Infrastructure;

using System.Reflection;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Configurations;
using FinanceChallenge.API.Auth.Infrastructure.Database;
using FinanceChallenge.API.Auth.Infrastructure.Services;
using FinanceChallenge.Infrastructure.Core.Implementations.Extentions;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] additionalAssemblies)
    {
        var assemblies = new List<Assembly> { typeof(Application.DependencyInjection).Assembly };
        assemblies.AddRange(additionalAssemblies);

        return services
               .AddServices(configuration)
               .AddDbContextWithEnvDbConnectionString<AppDbContext>(configuration)
               .AddHealthChecks(configuration)
               .AddAuthenticationInternal(configuration)
               .AddApplicationBasement(assemblies.ToArray());;
    }

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddInfrastructure(configuration, Array.Empty<Assembly>());
    }


    private static IServiceCollection AddAuthenticationInternal(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<JwkService>();
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IJwkTokenService, JwkTokenService>();
        // services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.AddSingleton<JwtSettings>(
            sp =>
                sp.GetRequiredService<IOptions<JwtSettings>>().Value);

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}