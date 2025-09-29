namespace FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;

using FluentValidation;

internal sealed class AddFavoriteCurrencyForUserCommandValidator: AbstractValidator<AddFavoriteCurrencyForUserCommand>
{
    public AddFavoriteCurrencyForUserCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.CurrencyIds).NotEmpty();
        RuleForEach(x => x.CurrencyIds).NotEmpty().WithMessage("Currency id {CollectionIndex} is required.");
    }
}