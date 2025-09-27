namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;

public record GetUserCurrenciesResponse()
{
    public required IEnumerable<CurrencyDto> UserCurrencies { get; init; }
}