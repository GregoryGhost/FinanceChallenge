namespace FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

public interface IAddFavoriteCurrencyForUserHandler : ICommandHandler<AddFavoriteCurrencyForUserCommand>;

internal sealed class AddFavoriteCurrencyForUserHandler : IAddFavoriteCurrencyForUserHandler
{
    private readonly IApplicationDbContext _dbContext;

    public AddFavoriteCurrencyForUserHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UnitResult<IError<DomainError>>> HandleAsync(AddFavoriteCurrencyForUserCommand command,
        CancellationToken cancellationToken)
    {
        var ids = command.CurrencyIds.Select(Ulid.Parse);
        var newEntities = _dbContext.Currencies.Where(c => ids.Contains(c.ExternalId))
                                    .Select(
                                        c => new FavoriteUserCurrency
                                        {
                                            UserId = Ulid.Parse(command.UserId),
                                            CurrencyId = c.Id
                                        });

        await _dbContext.FavoriteUserCurrencies.AddRangeAsync(newEntities, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return UnitResult.Success<IError<DomainError>>();
    }
}