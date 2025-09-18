namespace FinanceChallenge.API.Auth.Domain.Authorization;

using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public long Id { get; set; }
    
    [Required]
    public Ulid ExternalId { get; set; } = Ulid.NewUlid();
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [Required]
    public string PasswordHash { get; set; }
}