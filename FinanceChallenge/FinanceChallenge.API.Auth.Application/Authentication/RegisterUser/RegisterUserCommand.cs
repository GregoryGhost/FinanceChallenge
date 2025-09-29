namespace FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record RegisterUserCommand: ICommand, ICommand<RegisterUserResponse>
{
    public string Name { get; init; } = null!;

    public string Password { get; init; } = null!;
}