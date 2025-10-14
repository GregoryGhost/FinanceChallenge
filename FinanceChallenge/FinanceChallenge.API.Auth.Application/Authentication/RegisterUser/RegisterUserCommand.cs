namespace FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using FinanceChallenge.Application.Core.Abstractions.Messaging;

public record RegisterUserCommand: ICommand
{
    public string Name { get; init; } = null!;

    public string Password { get; init; } = null!;
}