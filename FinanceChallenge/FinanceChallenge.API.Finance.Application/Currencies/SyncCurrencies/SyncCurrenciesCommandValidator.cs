namespace FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;

using FluentValidation;

internal sealed class SyncCurrenciesCommandValidator: AbstractValidator<SyncCurrenciesCommand>
{
    public SyncCurrenciesCommandValidator()
    {
        RuleFor(x => x.Currencies).NotEmpty();
        RuleForEach(c => c.Currencies).NotEmpty().WithMessage("Currency {CollectionIndex} is required");
        RuleForEach(c => c.Currencies)
            .ChildRules(
                x =>
                {
                    x.RuleFor(y => y.Id).NotEmpty().MaximumLength(100);
                    x.RuleFor(y => y.Name).NotEmpty().MaximumLength(100);
                });
    }
}