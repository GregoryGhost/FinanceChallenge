namespace FinanceChallenge.API.Finance.Infrastructure.Database;

using FinanceChallenge.API.Finance.Domain.Currencies;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Currency> Currencies { get; set; } = null!;
    
    public DbSet<FavoriteUserCurrency> FavoriteUserCurrencies { get; set; } = null!;
}