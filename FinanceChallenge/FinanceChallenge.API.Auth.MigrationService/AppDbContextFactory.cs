namespace FinanceChallenge.API.Auth.MigrationService;

using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Infrastructure.Database;
using FinanceChallenge.Core;
using FinanceChallenge.Core.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class AppDbContextFactory: IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var dbConnectionString = DatabaseExtensions.GetDbConnectionStringFromEnv();
        optionsBuilder.UseNpgsql(dbConnectionString, b => b.MigrationsAssembly(typeof(AppDbContextFactory).Assembly.GetName().Name));

        return new AppDbContext(optionsBuilder.Options);
    }
}