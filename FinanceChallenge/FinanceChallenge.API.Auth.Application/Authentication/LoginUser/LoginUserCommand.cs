namespace FinanceChallenge.API.Auth.Application.Authentication.LoginUser;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record LoginUserCommand: ICommand<LoginUserResponse>
{
    public string Name { get; init; } = null!;
    public string Password { get; init; } = null!;
}