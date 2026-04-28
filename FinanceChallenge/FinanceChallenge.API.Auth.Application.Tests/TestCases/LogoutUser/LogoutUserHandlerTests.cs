namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.LogoutUser;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class LogoutUserHandlerTests : BaseDbTest<AppDbContext>
{
    private readonly ILogoutUserCommandHandler _handler;

#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    public LogoutUserHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _handler = new LogoutUserCommandHandler(DbContext);
    }

    [Test]
    public async Task TestLogoutUserShouldRevokeToken()
    {
        // Arrange
        var refreshToken = new RefreshToken
        {
            Token = "valid-refresh-token",
            UserId = 1,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };
        await DbContext.RefreshTokens.AddAsync(refreshToken);
        await DbContext.SaveChangesAsync();

        var command = new LogoutUserCommand
        {
            RefreshToken = "valid-refresh-token"
        };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.That(result.IsSuccess, Is.True);

        var storedToken = await DbContext.RefreshTokens.FirstAsync(t => t.Id == refreshToken.Id);
        storedToken.IsRevoked.Should().BeTrue();
    }

    [Test]
    public async Task TestLogoutUserShouldFailWhenTokenIsEmpty()
    {
        // Arrange
        var command = new LogoutUserCommand
        {
            RefreshToken = string.Empty
        };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The Refresh token is required");
    }

    [Test]
    public async Task TestLogoutUserShouldFailWhenTokenNotFound()
    {
        // Arrange
        var command = new LogoutUserCommand
        {
            RefreshToken = "missing-refresh-token"
        };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The Refresh token not found");
    }

    [Test]
    public async Task TestLogoutUserShouldFailWhenTokenAlreadyRevoked()
    {
        // Arrange
        var refreshToken = new RefreshToken
        {
            Token = "revoked-refresh-token",
            UserId = 1,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = true
        };
        await DbContext.RefreshTokens.AddAsync(refreshToken);
        await DbContext.SaveChangesAsync();

        var command = new LogoutUserCommand
        {
            RefreshToken = "revoked-refresh-token"
        };

        // Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The Token already revoked");
    }
}

