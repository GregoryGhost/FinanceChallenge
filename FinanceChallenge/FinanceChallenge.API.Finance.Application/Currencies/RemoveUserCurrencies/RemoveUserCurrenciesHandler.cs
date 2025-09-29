namespace FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

using Microsoft.EntityFrameworkCore;

public interface IRemoveUserCurrenciesHandler : ICommandHandler<RemoveUserCurrenciesCommand, RemoveUserCurrenciesResponse>;

internal sealed class RemoveUserCurrenciesHandler: IRemoveUserCurrenciesHandler
{
    private readonly IApplicationDbContext _dbContext;

    public RemoveUserCurrenciesHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<RemoveUserCurrenciesResponse, IError<DomainError>>> HandleAsync(RemoveUserCurrenciesCommand command, CancellationToken cancellationToken)
    {
        var idsToRemove = command.UserCurrencyIds;
        var currenciesToRemove = _dbContext.Currencies.Where(c => idsToRemove.Contains(c.ExternalId)).Select(c => c.Id);
        var userId = command.UserId;
        var records = await _dbContext.FavoriteUserCurrencies
                                      .Where(uc => uc.UserId == userId && currenciesToRemove.Contains(uc.CurrencyId))
                                      .ToListAsync(cancellationToken: cancellationToken);

        _dbContext.FavoriteUserCurrencies.RemoveRange(records);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}