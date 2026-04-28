namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.RefreshAccessToken;

using FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using FluentValidation.TestHelper;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class RefreshAccessTokenValidationTests
{
    private readonly RefreshAccessTokenCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenRefreshTokenIsEmpty()
    {
        var model = new RefreshAccessTokenCommand
        {
            RefreshToken = string.Empty
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldHaveErrorWhenRefreshTokenIsNull()
    {
        var model = new RefreshAccessTokenCommand
        {
            RefreshToken = null!
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldHaveErrorWhenRefreshTokenExceedsMaxLength()
    {
        var model = new RefreshAccessTokenCommand
        {
            RefreshToken = new string('a', 101) // 101 characters, max is 100
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldNotHaveErrorWhenRefreshTokenIsValid()
    {
        var model = new RefreshAccessTokenCommand
        {
            RefreshToken = "valid-refresh-token"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.RefreshToken);
    }

    [Test]
    public void ShouldNotHaveErrorWhenRefreshTokenIsAtMaxLength()
    {
        var model = new RefreshAccessTokenCommand
        {
            RefreshToken = new string('a', 100) // Exactly 100 characters
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.RefreshToken);
    }
}

