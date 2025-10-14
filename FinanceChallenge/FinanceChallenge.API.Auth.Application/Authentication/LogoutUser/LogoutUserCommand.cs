namespace FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using FinanceChallenge.Application.Core.Abstractions.Messaging;

public record LogoutUserCommand : ICommand
{
    public string RefreshToken { get; init; } = null!;
}