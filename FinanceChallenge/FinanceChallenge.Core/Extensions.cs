namespace FinanceChallenge.Core
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    public static class Extensions
    {
        private const string DB_CONNECTION_STRING = "DB_CONNECTION_STRING";

        public static IHostApplicationBuilder AddDbContextWithEnvDbConnectionString<TContext>(this IHostApplicationBuilder builder) where TContext : DbContext
        {
            var connectionString = GetDbConnectionStringFromEnv()
                                   ?? builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
                throw new ApplicationException("You should provide connection string to database.");
    
            builder.Services.AddDbContext<TContext>(
                optionsBuilder => optionsBuilder.UseNpgsql(
                    connectionString));

            return builder;
        }

        public static string? GetDbConnectionStringFromEnv()
        {
            return Environment.GetEnvironmentVariable(DB_CONNECTION_STRING);
        }
    }
}