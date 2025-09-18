namespace FinanceChallenge.API.Auth.Infrastructure.Database;

using FinanceChallenge.API.Auth.Domain.Authorization;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { set; get; } = null!;
    
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
}