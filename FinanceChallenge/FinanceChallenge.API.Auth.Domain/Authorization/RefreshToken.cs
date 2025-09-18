namespace FinanceChallenge.API.Auth.Domain.Authorization;

using System.ComponentModel.DataAnnotations;

public class RefreshToken
{
    [Key]
    public long Id { get; set; }
    public string Token { get; set; } = string.Empty;
    [Required]
    public long UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;
}