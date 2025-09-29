namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

using Microsoft.EntityFrameworkCore;

public interface IGetUserCurrenciesHandler : IQueryHandler<GetUserCurrenciesQuery, GetUserCurrenciesResponse>;

internal class GetUserCurrenciesHandler : IGetUserCurrenciesHandler
{
    private readonly IApplicationDbContext _dbContext;

    public GetUserCurrenciesHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<GetUserCurrenciesResponse, IError<DomainError>>> HandleAsync(GetUserCurrenciesQuery query, CancellationToken cancellationToken)
    {
        var userId = query.UserId;
        var userCurrencies = await _dbContext.FavoriteUserCurrencies
                                           .Where(uc => uc.UserId == userId)
                                           .Join(
                                               _dbContext.Currencies,
                                               uc => uc.CurrencyId,
                                               c => c.Id,
                                               (uc, c) => new CurrencyDto
                                               {
                                                   Id = c.Id.ToString(),
                                                   Name = c.Name,
                                                   Rate = c.Rate
                                               })
                                           .ToListAsync(cancellationToken: cancellationToken);

        return new GetUserCurrenciesResponse {UserCurrencies = userCurrencies };
    }
}