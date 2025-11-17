namespace FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using FluentValidation;

internal sealed class RefreshAccessTokenCommandValidator: AbstractValidator<RefreshAccessTokenCommand>
{
    public RefreshAccessTokenCommandValidator()
    {
        RuleFor(c => c.RefreshToken).NotEmpty().MaximumLength(100);
    }
}