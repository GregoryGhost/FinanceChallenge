namespace FinanceChallenge.API.Finance.Domain.Currencies;

public class Currency
{
    public Ulid ExternalId { get; set; } = Ulid.NewUlid();

    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string ProviderId { get; set; } = null!;

    /// <summary>
    /// This rate is related to the ruble.
    /// </summary>
    public decimal Rate { get; set; }
}