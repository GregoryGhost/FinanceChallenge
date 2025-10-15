namespace FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;

public record TokenInfo
{
    public string AccessToken { get; init; } = null!;

    public string RefreshToken { get; init; } = null!;
    
    public int ExpiresIn { get; init; }
}