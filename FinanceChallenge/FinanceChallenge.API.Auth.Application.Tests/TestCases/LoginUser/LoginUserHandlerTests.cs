namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.LoginUser;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Application.Authentication.LoginUser;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Database;

using FluentAssertions;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class LoginUserHandlerTests : BaseDbTest<AppDbContext>
{
    private readonly ILoginUserCommandHandler _handler;
    private readonly IPasswordHasher<User> _passwordHasher;

#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    public LoginUserHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _passwordHasher = new PasswordHasher<User>();
        var jwkTokenService = new FakeJwkTokenService();
        _handler = new LoginUserCommandHandler(DbContext, _passwordHasher, jwkTokenService);
    }

    [Test]
    public async Task TestLoginUserShouldBeSuccess()
    {
        //Arrange
        const string Password = "TestPassword123!";
        var user = new User
        {
            Name = "testuser",
            PasswordHash = _passwordHasher.HashPassword(null!, Password)
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var command = new LoginUserCommand
        {
            Name = "testuser",
            Password = Password
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        result.Value.Should().NotBeNull();
        result.Value!.AccessToken.Should().Be("fake-access-token");
        result.Value.RefreshToken.Should().Be("fake-refresh-token");
        result.Value.ExpiresIn.Should().Be(3600);
    }

    [Test]
    public async Task TestLoginUserShouldCreateRefreshToken()
    {
        //Arrange
        const string Password = "TestPassword123!";
        var user = new User
        {
            Name = "testuser",
            PasswordHash = _passwordHasher.HashPassword(null!, Password)
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var command = new LoginUserCommand
        {
            Name = "testuser",
            Password = Password
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var refreshToken = await DbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.UserId == user.Id && t.Token == "fake-refresh-token");
        refreshToken.Should().NotBeNull();
        refreshToken!.UserId.Should().Be(user.Id);
        refreshToken.Token.Should().Be("fake-refresh-token");
        refreshToken.IsRevoked.Should().BeFalse();
        refreshToken.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(7), TimeSpan.FromMinutes(1));
    }

    [Test]
    public async Task TestLoginUserWithNonExistentUserShouldFail()
    {
        //Arrange
        var command = new LoginUserCommand
        {
            Name = "nonexistentuser",
            Password = "TestPassword123!"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("Invalid username or password");
    }

    [Test]
    public async Task TestLoginUserWithWrongPasswordShouldFail()
    {
        //Arrange
        const string Password = "TestPassword123!";
        var user = new User
        {
            Name = "testuser",
            PasswordHash = _passwordHasher.HashPassword(null!, Password)
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var command = new LoginUserCommand
        {
            Name = "testuser",
            Password = "WrongPassword123!"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("Invalid username or password");
    }

    [Test]
    public async Task TestLoginUserShouldNotCreateRefreshTokenWhenLoginFails()
    {
        //Arrange
        var command = new LoginUserCommand
        {
            Name = "nonexistentuser",
            Password = "TestPassword123!"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);

        var refreshTokenCount = await DbContext.RefreshTokens.CountAsync();
        refreshTokenCount.Should().Be(0);
    }
}

internal class FakeJwkTokenService : IJwkTokenService
{
    public Task<TokenInfo> GenerateTokenAsync(User user)
    {
        var tokenInfo = new TokenInfo
        {
            AccessToken = "fake-access-token",
            RefreshToken = "fake-refresh-token",
            ExpiresIn = 3600
        };

        return Task.FromResult(tokenInfo);
    }

    public Task<IJwkInfo> GetJwkAsync()
    {
        throw new NotImplementedException();
    }
}

