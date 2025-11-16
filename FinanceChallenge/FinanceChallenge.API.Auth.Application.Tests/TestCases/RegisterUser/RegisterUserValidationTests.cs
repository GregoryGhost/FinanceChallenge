namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.RegisterUser;

using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using FluentValidation.TestHelper;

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
        var model = new RegisterUserCommand
        {
            Name = "testuser",
            Password = new string('a', 100) // Exactly 100 characters
        };
        var result = _validator.TestValidate(model);
        result.ShouldNotHaveValidationErrorFor(command => command.Password);
    }
}

