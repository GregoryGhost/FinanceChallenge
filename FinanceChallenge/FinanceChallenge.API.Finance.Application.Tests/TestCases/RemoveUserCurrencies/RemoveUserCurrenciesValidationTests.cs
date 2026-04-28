namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.RemoveUserCurrencies;

using FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using FluentValidation.TestHelper;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class RemoveUserCurrenciesValidationTests
{
    private readonly RemoveUserCurrenciesCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenCurrenciesAreEmpty()
    {
        var model = new RemoveUserCurrenciesCommand
        {
            UserId = Ulid.NewUlid(),
            UserCurrencyIds = []
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.UserCurrencyIds);
    }

    [Test]
    public void ShouldHaveErrorWhenCurrenciesAreNull()
    {
        var model = new RemoveUserCurrenciesCommand
        {
            UserId = Ulid.NewUlid(),
            UserCurrencyIds = null!
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.UserCurrencyIds);
    }

    [Test]
    public void ShouldHaveErrorWhenCurrenciesContainsNull()
    {
        var model = new RemoveUserCurrenciesCommand
        {
            UserId = Ulid.NewUlid(),
            UserCurrencyIds = [Ulid.Empty]
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.UserCurrencyIds);
    }

    [Test]
    public void ShouldHaveErrorWhenUserIsEmpty()
    {
        var model = new RemoveUserCurrenciesCommand
        {
            UserId = Ulid.Empty,
            UserCurrencyIds = [Ulid.NewUlid(),]
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.UserId);
    }
}