namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.LoginUser;

using FinanceChallenge.API.Auth.Application.Authentication.LoginUser;

using FluentValidation.TestHelper;
using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class LoginUserValidationTests
{
    private readonly LoginUserCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenNameIsEmpty()
    {
        var model = new LoginUserCommand
        {
            Name = string.Empty,
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Test]
    public void ShouldHaveErrorWhenNameIsNull()
    {
        var model = new LoginUserCommand
        {
            Name = null!,
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Test]
    public void ShouldHaveErrorWhenNameExceedsMaxLength()
    {
        var model = new LoginUserCommand
        {
            Name = new string('a', 101), // 101 characters, max is 100
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordIsEmpty()
    {
        var model = new LoginUserCommand
        {
            Name = "testuser",
            Password = string.Empty
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordIsNull()
    {
        var model = new LoginUserCommand
        {
            Name = "testuser",
            Password = null!
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordExceedsMaxLength()
    {
        var model = new LoginUserCommand
        {
            Name = "testuser",
            Password = new string('a', 101) // 101 characters, max is 100
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldNotHaveErrorWhenNameIsValid()
    {
        var model = new LoginUserCommand
        {
            Name = "testuser",
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Name);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPasswordIsValid()
    {
        var model = new LoginUserCommand
        {
            Name = "testuser",
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldNotHaveErrorWhenNameIsAtMaxLength()
    {
        var model = new LoginUserCommand
        {
            Name = new string('a', 100), // Exactly 100 characters
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Name);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPasswordIsAtMaxLength()
    {
        var model = new LoginUserCommand
        {
            Name = "testuser",
            Password = new string('a', 100) // Exactly 100 characters
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }
}

