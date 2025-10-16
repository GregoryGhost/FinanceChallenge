namespace FinanceChallenge.API.Finance.Infrastructure.Database;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.API.Finance.Domain.Currencies;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<Currency> Currencies { get; set; } = null!;
    
    public DbSet<FavoriteUserCurrency> FavoriteUserCurrencies { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.HasDefaultSchema(Schemas.DEFAULT);
    }
}