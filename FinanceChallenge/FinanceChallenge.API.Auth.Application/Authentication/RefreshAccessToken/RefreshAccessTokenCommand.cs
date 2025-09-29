namespace FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record RefreshAccessTokenCommand : ICommand<RefreshAccessTokenResponse>
{
    public string RefreshToken { get; init; } = null!;
}