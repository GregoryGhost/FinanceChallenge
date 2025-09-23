namespace FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;

public record GetCurrenciesResponse()
{
    public required IEnumerable<CurrencyDto> Currencies { get; init; }
}