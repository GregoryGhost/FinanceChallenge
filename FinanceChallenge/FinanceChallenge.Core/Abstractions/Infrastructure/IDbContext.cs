namespace FinanceChallenge.Core.Abstractions.Infrastructure;

public interface IDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}