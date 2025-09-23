namespace FinanceChallenge.API.Auth.Application.Abstractions.Data;

using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Core.Abstractions.Infrastructure;

using Microsoft.EntityFrameworkCore;

public interface IApplicationDbContext: IDbContext
{
    public DbSet<User> Users { set; get; }
    
    public DbSet<RefreshToken> RefreshTokens { get; set; }
}