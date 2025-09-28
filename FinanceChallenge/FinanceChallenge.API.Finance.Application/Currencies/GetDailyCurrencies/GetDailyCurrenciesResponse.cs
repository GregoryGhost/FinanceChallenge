namespace FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;

public record GetDailyCurrenciesResponse
{
    public IReadOnlyCollection<CurrencyDto> Currencies { get; init; } = Array.Empty<CurrencyDto>();
}