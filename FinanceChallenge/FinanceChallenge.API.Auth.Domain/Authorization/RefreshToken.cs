namespace FinanceChallenge.API.Auth.Domain.Authorization;

using System.ComponentModel.DataAnnotations;

public class RefreshToken
{
    public long Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public long UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;
}