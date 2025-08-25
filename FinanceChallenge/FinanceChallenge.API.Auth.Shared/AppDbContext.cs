namespace FinanceChallenge.API.Auth.Shared;

using FinanceChallenge.API.Auth.Shared.Models;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { set; get; } = null!;
}