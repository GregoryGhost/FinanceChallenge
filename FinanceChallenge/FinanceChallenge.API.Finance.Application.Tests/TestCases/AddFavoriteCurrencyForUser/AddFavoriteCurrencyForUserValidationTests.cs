namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.AddFavoriteCurrencyForUser;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;

using FluentValidation.TestHelper;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class AddFavoriteCurrencyForUserValidationTests
{
    private readonly AddFavoriteCurrencyForUserCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenUserIsEmpty()
    {
        var model = new AddFavoriteCurrencyForUserCommand
        {
            UserId = Ulid.Empty,
            CurrencyIds = [Ulid.NewUlid(), ]
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.UserId);
    }
    
    [Test]
    public void ShouldHaveErrorWhenCurrenciesAreEmpty()
    {
        var model = new AddFavoriteCurrencyForUserCommand
        {
            UserId = Ulid.NewUlid(),
            CurrencyIds = []
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.CurrencyIds);
    }
    
    [Test]
    public void ShouldHaveErrorWhenCurrenciesAreNull()
    {
        var model = new AddFavoriteCurrencyForUserCommand
        {
            UserId = Ulid.NewUlid(),
            CurrencyIds = null!
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.CurrencyIds);
    }
    
    [Test]
    public void ShouldHaveErrorWhenCurrenciesContainsNull()
    {
        var model = new AddFavoriteCurrencyForUserCommand
        {
            UserId = Ulid.NewUlid(),
            CurrencyIds = [Ulid.Empty]
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.CurrencyIds);
    }
}