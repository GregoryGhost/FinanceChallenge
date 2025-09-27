namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

public record GetUserRatesResponse
{
    public required IEnumerable<CurrencyDto> Rates { get; init; }
}