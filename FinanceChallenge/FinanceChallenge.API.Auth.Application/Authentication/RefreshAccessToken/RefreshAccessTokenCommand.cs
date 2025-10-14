namespace FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using FinanceChallenge.Application.Core.Abstractions.Messaging;

public record RefreshAccessTokenCommand : ICommand<RefreshAccessTokenResponse>
{
    public string RefreshToken { get; init; } = null!;
}