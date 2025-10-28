namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;

public record GetUserRatesResponse
{
    public required IEnumerable<CurrencyDto> Rates { get; init; }
}