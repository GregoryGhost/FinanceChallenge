namespace FinanceChallenge.API.Auth.Application.Abstractions.Data;

using FinanceChallenge.API.Auth.Domain.Authorization;

using Microsoft.EntityFrameworkCore;

public interface IApplicationDbContext
{
    public DbSet<User> Users { set; get; }
    
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
