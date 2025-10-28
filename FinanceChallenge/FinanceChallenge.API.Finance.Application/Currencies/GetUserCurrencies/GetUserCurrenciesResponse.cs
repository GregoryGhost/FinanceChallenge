namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;

public record GetUserCurrenciesResponse()
{
    public required IEnumerable<CurrencyDto> UserCurrencies { get; init; }
}