namespace FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using FluentValidation;

internal sealed class LogoutUserCommandValidator: AbstractValidator<LogoutUserCommand>
{
    public LogoutUserCommandValidator()
    {
        RuleFor(c => c.RefreshToken).NotEmpty().MaximumLength(100);
    }
}