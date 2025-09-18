namespace FinanceChallenge.API.Auth.Infrastructure;

using FinanceChallenge.API.Auth.Domain.Authorization;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { set; get; } = null!;
    
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
                    .Property(o => o.ExternalId)
                    .HasConversion(
                        v => v.ToString(),
                        v => Ulid.Parse(v));
    }
}