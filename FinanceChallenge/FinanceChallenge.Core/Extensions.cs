namespace FinanceChallenge.Core
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    public static class Extensions
    {
        public static IHostApplicationBuilder AddDbContextWithEnvDbConnectionString<TContext>(this IHostApplicationBuilder builder) where TContext : DbContext
        {
            var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                                   ?? builder.Configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
                throw new ApplicationException("You should provide connection string to database.");
    
            builder.Services.AddDbContext<TContext>(
                optionsBuilder => optionsBuilder.UseNpgsql(
                    connectionString));

            return builder;
        }
    }
}