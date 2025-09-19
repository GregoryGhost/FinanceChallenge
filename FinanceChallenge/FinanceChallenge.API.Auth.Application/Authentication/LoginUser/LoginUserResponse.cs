namespace FinanceChallenge.API.Auth.Application.Authentication.LoginUser;

public record LoginUserResponse
{
    public required string AccessToken { get; init; }

    public long ExpiresIn { get; init; }

    public required string RefreshToken { get; init; }
}