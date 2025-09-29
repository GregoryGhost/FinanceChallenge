namespace FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record LogoutUserCommand : ICommand
{
    public string RefreshToken { get; init; } = null!;
}