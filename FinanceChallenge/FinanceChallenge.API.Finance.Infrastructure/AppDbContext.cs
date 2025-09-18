namespace FinanceChallenge.API.Finance.Infrastructure;

using FinanceChallenge.API.Finance.Domain.Currency;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Currency> Currencies { get; set; } = null!;
    
    public DbSet<FavoriteUserCurrency> FavoriteUserCurrencies { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FavoriteUserCurrency>()
                    .HasKey(f => new { f.UserId, f.CurrencyId });
        modelBuilder.Entity<Currency>()
          .Property(o => o.ExternalId)
          .HasConversion(
              v => v.ToString(),
              v => Ulid.Parse(v));
        
        modelBuilder.Entity<FavoriteUserCurrency>()
                    .Property(e => e.UserId)
                    .HasConversion(
                        v => v.ToString(),
                        v => Ulid.Parse(v));
    }
}