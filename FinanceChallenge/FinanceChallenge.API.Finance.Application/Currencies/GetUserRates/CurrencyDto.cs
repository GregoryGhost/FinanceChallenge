namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

public record CurrencyDto
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal Rate { get; set; }
}