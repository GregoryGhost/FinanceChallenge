namespace FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.EntityFrameworkCore;

public interface IRemoveUserCurrenciesCommandHandler : ICommandHandler<RemoveUserCurrenciesCommand>;

internal sealed class RemoveUserCurrenciesCommandHandler: IRemoveUserCurrenciesCommandHandler
{
    private readonly IApplicationDbContext _dbContext;

    public RemoveUserCurrenciesCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UnitResult<IError<DomainError>>> HandleAsync(RemoveUserCurrenciesCommand command, CancellationToken cancellationToken)
    {
        var idsToRemove = command.UserCurrencyIds;
        var currenciesToRemove = _dbContext.Currencies.Where(c => idsToRemove.Contains(c.ExternalId)).Select(c => c.Id);
        var userId = command.UserId;
        var records = await _dbContext.FavoriteUserCurrencies
                                      .Where(uc => uc.UserId == userId && currenciesToRemove.Contains(uc.CurrencyId))
                                      .ToListAsync(cancellationToken: cancellationToken);

        _dbContext.FavoriteUserCurrencies.RemoveRange(records);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return UnitResult.Success<IError<DomainError>>();
    }
}