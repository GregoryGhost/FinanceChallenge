namespace FinanceChallenge.API.Auth.Domain.Authorization;

using System.ComponentModel.DataAnnotations;

public class User
{
    public long Id { get; set; }
    
    public Ulid ExternalId { get; set; } = Ulid.NewUlid();
    public string Name { get; set; }
    
    public string PasswordHash { get; set; }
}