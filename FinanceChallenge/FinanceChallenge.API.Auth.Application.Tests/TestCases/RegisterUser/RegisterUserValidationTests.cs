namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.RegisterUser;

using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using FluentValidation.TestHelper;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class RegisterUserValidationTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Test]
    public void ShouldHaveErrorWhenNameIsEmpty()
    {
        var model = new RegisterUserCommand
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
        var model = new RegisterUserCommand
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
        var model = new RegisterUserCommand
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
        var model = new RegisterUserCommand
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
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = null!
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordIsTooShort()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "Aa1!Aa1!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordMissingUppercase()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "validpassword1!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordMissingLowercase()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "VALIDPASSWORD1!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordMissingDigit()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "ValidPass!!!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordMissingSpecialCharacter()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "ValidPass1234"
        };
        var result = _validator.TestValidate(model);
        result.ShouldHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldHaveErrorWhenPasswordExceedsMaxLength()
    {
        var model = new RegisterUserCommand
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
        var model = new RegisterUserCommand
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
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "TestPassword123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPasswordMeetsAllRequirements()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "ValidPass123!"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldNotHaveErrorWhenPasswordIsAtMinimumLength()
    {
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "Aa1!Bb2@Cc3#"
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }

    [Test]
    public void ShouldNotHaveErrorWhenNameIsAtMaxLength()
    {
        var model = new RegisterUserCommand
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
        var password = "Aa1!" + new string('b', 96); // total length 100, includes all required types
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = password
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }
}

