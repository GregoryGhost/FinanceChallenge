namespace FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record LogoutUserCommand : ICommand<LogoutUserResponse>
{
    public string RefreshToken { get; init; } = null!;
}