namespace FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;

using System.Diagnostics;
using System.Globalization;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;
using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

public interface IGetDailyCurrenciesQueryHandler : IQueryHandler<GetDailyCurrenciesQuery, GetDailyCurrenciesResponse>;

internal sealed class GetDailyCurrenciesQueryHandler : IGetDailyCurrenciesQueryHandler
{
    private readonly IBankService _bankService;

    public GetDailyCurrenciesQueryHandler(IBankService bankService)
    {
        _bankService = bankService;
    }

    public async Task<Result<GetDailyCurrenciesResponse, IError<DomainError>>> HandleAsync(GetDailyCurrenciesQuery query,
        CancellationToken cancellationToken)
    {
        var exchangeRates = await _bankService.GetExchangeRatesAsync(cancellationToken);

        var dtos = exchangeRates.Valutes.Where(
                                    x => !string.IsNullOrEmpty(x.Id) && !string.IsNullOrEmpty(x.Name) &&
                                         !string.IsNullOrEmpty(x.VunitRate))
                                .Select(
                                    v =>
                                    {
                                        Debug.Assert(v.VunitRate != null, "v.VunitRate != null");
                                        var rate = decimal.Parse(v.VunitRate.Replace(',', '.'), CultureInfo.InvariantCulture);
                                        Debug.Assert(v.Name != null, "v.Name != null");
                                        Debug.Assert(v.Id != null, "v.Id != null");
                                        
                                        return new CurrencyDto
                                        {
                                            Id = v.Id,
                                            Name = v.Name,
                                            Rate = rate,
                                        };
                                    })
                                .ToArray();

        var response = new GetDailyCurrenciesResponse
        {
            Currencies = dtos
        };

        return response;
    }
}