namespace FinanceChallenge.API.Auth.Domain;

using FinanceChallenge.API.Auth.Domain.Models;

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