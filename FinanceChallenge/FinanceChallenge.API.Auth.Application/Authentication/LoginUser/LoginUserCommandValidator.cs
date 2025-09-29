namespace FinanceChallenge.API.Auth.Application.Authentication.LoginUser;

using FluentValidation;

internal sealed class LoginUserCommandValidator: AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Password).NotEmpty().MaximumLength(100);
    }
}
