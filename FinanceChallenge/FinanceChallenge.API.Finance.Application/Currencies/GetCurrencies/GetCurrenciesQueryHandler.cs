namespace FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.EntityFrameworkCore;

public interface IGetCurrenciesQueryHandler : IQueryHandler<GetCurrenciesQuery, GetCurrenciesResponse>;

internal sealed class GetCurrenciesQueryHandler: IGetCurrenciesQueryHandler
{
    private readonly IApplicationDbContext _dbContext;

    public GetCurrenciesQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<GetCurrenciesResponse, IError<DomainError>>> HandleAsync(GetCurrenciesQuery query, CancellationToken cancellationToken)
    {
        var currencies = await _dbContext.Currencies
                                       .Select(
                                           c => new CurrencyDto
                                           {
                                               Id = c.ExternalId.ToString(),
                                               Name = c.Name,
                                               Rate = c.Rate
                                           })
                                       .ToListAsync(cancellationToken: cancellationToken);

        var response = new GetCurrenciesResponse
        {
            Currencies = currencies
        };

        return response;
    }
}