namespace FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using FluentValidation;

internal sealed class RefreshAccessTokenCommandValidator: AbstractValidator<LogoutUserCommand>
{
    public RefreshAccessTokenCommandValidator()
    {
        RuleFor(c => c.RefreshToken).NotEmpty().MaximumLength(100);
    }
}