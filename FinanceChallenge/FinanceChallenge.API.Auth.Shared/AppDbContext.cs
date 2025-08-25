namespace FinanceChallenge.API.Auth.Shared;

using FinanceChallenge.API.Auth.Shared.Models;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { set; get; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
                    .Property(o => o.ExternalId)
                    .HasConversion(
                        v => v.ToString(),
                        v => Ulid.Parse(v));
    }
}