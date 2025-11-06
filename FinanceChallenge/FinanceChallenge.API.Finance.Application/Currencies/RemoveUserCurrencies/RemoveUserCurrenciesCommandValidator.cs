namespace FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using FluentValidation;

internal sealed class RemoveUserCurrenciesCommandValidator: AbstractValidator<RemoveUserCurrenciesCommand>
{
    public RemoveUserCurrenciesCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
        RuleFor(c => c.UserCurrencyIds).NotEmpty();
        RuleForEach(x => x.UserCurrencyIds).NotEmpty().WithMessage("Currency id {CollectionIndex} is required.");
    }
}