namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.EntityFrameworkCore;

public interface IGetUserRatesQueryHandler : IQueryHandler<GetUserRatesQuery, GetUserRatesResponse>;

internal class GetUserRatesQueryHandler : IGetUserRatesQueryHandler
{
    private readonly IApplicationDbContext _dbContext;

    public GetUserRatesQueryHandler(IApplicationDbContext dbContext)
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