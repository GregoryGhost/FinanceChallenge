namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.LogoutUser;

using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using FluentValidation.TestHelper;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class LogoutUserValidationTests
{
    private readonly LogoutUserCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenRefreshTokenIsEmpty()
    {
        var model = new LogoutUserCommand
        {
            RefreshToken = string.Empty
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldHaveErrorWhenRefreshTokenIsNull()
    {
        var model = new LogoutUserCommand
        {
            RefreshToken = null!
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldHaveErrorWhenRefreshTokenExceedsMaxLength()
    {
        var model = new LogoutUserCommand
        {
            RefreshToken = new string('a', 101)
        };

        var result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldNotHaveErrorWhenRefreshTokenIsValid()
    {
        var model = new LogoutUserCommand
        {
            RefreshToken = "valid-refresh-token"
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldNotHaveErrorWhenRefreshTokenIsAtMaxLength()
    {
        var model = new LogoutUserCommand
        {
            RefreshToken = new string('a', 100)
        };

        var result = _validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(command => command.RefreshToken);
    }
}

