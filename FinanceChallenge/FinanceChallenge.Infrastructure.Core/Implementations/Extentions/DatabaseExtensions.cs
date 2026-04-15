namespace FinanceChallenge.Infrastructure.Core.Implementations.Extentions
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

    public static class DatabaseExtensions
    {
        private const string DB_CONNECTION_STRING = "DB_CONNECTION_STRING";

        public static IServiceCollection AddDbContextWithEnvDbConnectionString<TContext>(
            this IServiceCollection services, 
            IConfiguration configuration,
            Action<NpgsqlDbContextOptionsBuilder>? npgsqlOptionsAction = null) where TContext : DbContext
        {
            var connectionString = GetDbConnectionString(configuration);
    
            services.AddDbContext<TContext>(optionsBuilder => optionsBuilder.UseNpgsql(connectionString, npgsqlOptionsAction));
            
            services.AddScoped<DbContext>(sp => sp.GetRequiredService<TContext>());

            // Register as implemented interfaces
            var interfaceTypes = typeof(TContext).GetInterfaces()
                .Where(i => i != typeof(IDisposable) && i != typeof(IAsyncDisposable));
            
            foreach (var interfaceType in interfaceTypes)
            {
                services.AddScoped(interfaceType, sp => sp.GetRequiredService<TContext>());
            }

            return services;
        }

        public static string? GetDbConnectionStringFromEnv()
        {
            return Environment.GetEnvironmentVariable(DB_CONNECTION_STRING);
        }

        public static string GetDbConnectionString(IConfiguration configuration)
        {
            var connectionString = GetDbConnectionStringFromEnv()
                                   ?? configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
                throw new ApplicationException("You should provide connection string to database.");
            
            return connectionString;
        }
    }
}