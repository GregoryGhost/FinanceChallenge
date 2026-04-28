namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.RegisterUser;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Database;

using FluentAssertions;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class RegisterUserHandlerTests : BaseDbTest<AppDbContext>
{
    private readonly IRegisterUserCommandHandler _handler;
    private readonly IPasswordHasher<User> _passwordHasher;

#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    public RegisterUserHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _passwordHasher = new PasswordHasher<User>();
        _handler = new RegisterUserCommandHandler(DbContext, _passwordHasher);
    }

    [Test]
    public async Task TestRegisterUserShouldBeSuccess()
    {
        //Arrange
        var command = new RegisterUserCommand
        {
            Name = "testuser",
            Password = "TestPassword123!"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.Users.FirstOrDefaultAsync(u => u.Name == command.Name);
        actual.Should().NotBeNull();
        actual!.Name.Should().Be(command.Name);
        actual.PasswordHash.Should().NotBeNullOrEmpty();
        actual.PasswordHash.Should().NotBe(command.Password);
        actual.ExternalId.Should().NotBe(Ulid.Empty);
    }

    [Test]
    public async Task TestRegisterUserShouldHashPassword()
    {
        //Arrange
        var command = new RegisterUserCommand
        {
            Name = "testuser2",
            Password = "TestPassword123!"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Name == command.Name);
        user.Should().NotBeNull();
        
        var verificationResult = _passwordHasher.VerifyHashedPassword(user!, user!.PasswordHash, command.Password);
        verificationResult.Should().Be(PasswordVerificationResult.Success);
    }

    [Test]
    public async Task TestRegisterUserWithDuplicateNameShouldFail()
    {
        //Arrange
        var existingUser = new User
        {
            Name = "existinguser",
            PasswordHash = "hashedpassword"
        };
        await DbContext.Users.AddAsync(existingUser);
        await DbContext.SaveChangesAsync();

        var command = new RegisterUserCommand
        {
            Name = "existinguser",
            Password = "TestPassword123!"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("A user with the same name already exists");

        var userCount = await DbContext.Users.CountAsync(u => u.Name == command.Name);
        userCount.Should().Be(1);
    }

    [Test]
    public async Task TestRegisterUserShouldCreateUserWithUniqueExternalId()
    {
        //Arrange
        var command1 = new RegisterUserCommand
        {
            Name = "user1",
            Password = "Password1!"
        };

        var command2 = new RegisterUserCommand
        {
            Name = "user2",
            Password = "Password2!"
        };

        //Act
        var result1 = await _handler.HandleAsync(command1, CancellationToken.None);
        var result2 = await _handler.HandleAsync(command2, CancellationToken.None);

        //Assert
        Assert.That(result1.IsSuccess, Is.True);
        Assert.That(result2.IsSuccess, Is.True);

        var user1 = await DbContext.Users.FirstOrDefaultAsync(u => u.Name == command1.Name);
        var user2 = await DbContext.Users.FirstOrDefaultAsync(u => u.Name == command2.Name);

        user1.Should().NotBeNull();
        user2.Should().NotBeNull();
        user1!.ExternalId.Should().NotBe(user2!.ExternalId);
    }
}

