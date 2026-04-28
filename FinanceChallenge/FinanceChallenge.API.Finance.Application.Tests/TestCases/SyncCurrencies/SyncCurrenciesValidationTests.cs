namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.SyncCurrencies;

using FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;

using FluentValidation.TestHelper;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class SyncCurrenciesValidationTests
{
    private readonly SyncCurrenciesCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenCurrenciesAreEmpty()
    {
        var model = new SyncCurrenciesCommand
        {
            Currencies = []
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Currencies);
    }

    [Test]
    public void ShouldHaveErrorWhenCurrenciesAreNull()
    {
        var model = new SyncCurrenciesCommand
        {
            Currencies = null!
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Currencies);
    }

    [Test]
    public void ShouldHaveErrorWhenCurrenciesContainsNull()
    {
        var model = new SyncCurrenciesCommand
        {
            Currencies = [null!]
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Currencies);
    }
}