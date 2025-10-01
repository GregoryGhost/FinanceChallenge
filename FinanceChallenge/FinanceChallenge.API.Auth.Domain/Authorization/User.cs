namespace FinanceChallenge.API.Auth.Domain.Authorization;

public class User
{
    public Ulid ExternalId { get; set; } = Ulid.NewUlid();

    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;
}