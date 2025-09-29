namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

using Microsoft.EntityFrameworkCore;

public interface IGetUserRatesHandler : IQueryHandler<GetUserRatesQuery, GetUserRatesResponse>;

internal class GetUserRatesHandler : IGetUserRatesHandler
{
    private readonly IApplicationDbContext _dbContext;

    public GetUserRatesHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<GetUserRatesResponse, IError<DomainError>>> HandleAsync(GetUserRatesQuery query,
        CancellationToken cancellationToken)
    {
        var userId = query.UserId;
        var rates = await _dbContext.FavoriteUserCurrencies
                                    .Where(uc => uc.UserId == userId)
                                    .Join(
                                        _dbContext.Currencies,
                                        uc => uc.CurrencyId,
                                        c => c.Id,
                                        (uc, c) => new CurrencyDto
                                        {
                                            Id = c.ExternalId.ToString(),
                                            Name = c.Name,
                                            Rate = c.Rate
                                        })
                                    .ToListAsync();

        return new GetUserRatesResponse {Rates = rates};
    }
}