namespace FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using FluentValidation;

internal sealed class RegisterUserCommandValidator: AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Password).NotEmpty().MaximumLength(100);
    }
}