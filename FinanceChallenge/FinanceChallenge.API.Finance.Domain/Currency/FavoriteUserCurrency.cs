namespace FinanceChallenge.API.Finance.Domain.Currency;

using System.ComponentModel.DataAnnotations;

public class FavoriteUserCurrency
{
    [Required]
    public long CurrencyId { get; set; }
    [Required]
    public Ulid UserId { get; set; }
}