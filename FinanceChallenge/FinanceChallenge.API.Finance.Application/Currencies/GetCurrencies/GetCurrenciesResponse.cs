namespace FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;

public record GetCurrenciesResponse()
{
    public required IEnumerable<CurrencyDto> Currencies { get; init; }
}