namespace FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using FluentValidation;

internal sealed class RemoveUserCurrenciesCommandValidator: AbstractValidator<RemoveUserCurrenciesCommand>
{
    public RemoveUserCurrenciesCommandValidator()
    {
        RuleFor(c => c.UserCurrencyIds).NotEmpty();
    }
}