namespace FinanceChallenge.API.Finance.Domain.Currencies;

public class FavoriteUserCurrency
{
    public long CurrencyId { get; set; }

    public Ulid UserId { get; set; }
}