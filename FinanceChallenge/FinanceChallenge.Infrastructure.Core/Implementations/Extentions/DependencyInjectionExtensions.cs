namespace FinanceChallenge.Infrastructure.Core.Implementations.Extentions;

using System.Reflection;

using FinanceChallenge.Application.Core.Abstractions.Messaging;
using FinanceChallenge.Infrastructure.Core.Abstractions.Behaviors;
using FinanceChallenge.Infrastructure.Core.Implementations;

using FluentValidation;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationBasement(this IServiceCollection services, params Assembly[] assemblies)
    {
        var allAssemblies = new List<Assembly> { typeof(DependencyInjection).Assembly };
        allAssemblies.AddRange(assemblies);

        services.Scan(scan => scan.FromAssemblies(allAssemblies)
                                  .AddClasses(classes => classes.Where(type => 
                                      !typeof(BackgroundService).IsAssignableFrom(type) && 
                                      !typeof(IHostedService).IsAssignableFrom(type)), publicOnly: false)
                                  .AsImplementedInterfaces()
                                  .WithScopedLifetime());

        /*services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationDecorator.CommandHandler<,>));
        services.Decorate(typeof(ICommandHandler<>), typeof(ValidationDecorator.CommandBaseHandler<>));

        services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingDecorator.QueryHandler<,>));
        services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingDecorator.CommandHandler<,>));
        services.Decorate(typeof(ICommandHandler<>), typeof(LoggingDecorator.CommandBaseHandler<>));*/
        
        foreach (var assembly in allAssemblies)
        {
            services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        }

        return services;
    }
    
    public static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddHealthChecks()
            .AddNpgSql(DatabaseExtensions.GetDbConnectionString(configuration));

        return services;
    }
}
