namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.RefreshAccessToken;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;

public class RefreshAccessTokenHandlerTests : BaseDbTest<AppDbContext>
{
    private readonly IRefreshAccessTokenHandler _handler;
    private readonly FakeJwkTokenService _jwkTokenService;

#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    public RefreshAccessTokenHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _jwkTokenService = new FakeJwkTokenService();
        _handler = new RefreshAccessTokenTokenHandler(DbContext, _jwkTokenService);
    }

    [Test]
    public async Task TestRefreshAccessTokenShouldBeSuccess()
    {
        //Arrange
        var user = new User
        {
            Name = "testuser",
            PasswordHash = "hashedpassword"
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var refreshToken = new RefreshToken
        {
            Token = "valid-refresh-token",
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };
        await DbContext.RefreshTokens.AddAsync(refreshToken);
        await DbContext.SaveChangesAsync();

        var command = new RefreshAccessTokenCommand
        {
            RefreshToken = "valid-refresh-token"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        result.Value.Should().NotBeNull();
        result.Value!.AccessToken.Should().Be("fake-access-token");
        result.Value.RefreshToken.Should().Be("fake-refresh-token");
        result.Value.ExpiresIn.Should().Be(3600);

        // Verify old token is revoked
        var oldToken = await DbContext.RefreshTokens.FirstOrDefaultAsync(t => t.Id == refreshToken.Id);
        oldToken.Should().NotBeNull();
        oldToken!.IsRevoked.Should().BeTrue();

        // Verify new token is created
        var newToken = await DbContext.RefreshTokens.FirstOrDefaultAsync(t => t.Token == "fake-refresh-token");
        newToken.Should().NotBeNull();
        newToken!.UserId.Should().Be(user.Id);
        newToken.IsRevoked.Should().BeFalse();
        newToken.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddDays(7), TimeSpan.FromMinutes(1));
    }

    [Test]
    public async Task TestRefreshAccessTokenWithTokenNotFoundShouldFail()
    {
        //Arrange
        var command = new RefreshAccessTokenCommand
        {
            RefreshToken = "non-existent-token"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The Refresh token not found");
    }

    [Test]
    public async Task TestRefreshAccessTokenWithExpiredTokenShouldFail()
    {
        //Arrange
        var user = new User
        {
            Name = "testuser",
            PasswordHash = "hashedpassword"
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var refreshToken = new RefreshToken
        {
            Token = "expired-refresh-token",
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(-1), // Expired
            IsRevoked = false
        };
        await DbContext.RefreshTokens.AddAsync(refreshToken);
        await DbContext.SaveChangesAsync();

        var command = new RefreshAccessTokenCommand
        {
            RefreshToken = "expired-refresh-token"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The Refresh token is invalid or expired");
    }

    [Test]
    public async Task TestRefreshAccessTokenWithRevokedTokenShouldFail()
    {
        //Arrange
        var user = new User
        {
            Name = "testuser",
            PasswordHash = "hashedpassword"
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var refreshToken = new RefreshToken
        {
            Token = "revoked-refresh-token",
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = true // Revoked
        };
        await DbContext.RefreshTokens.AddAsync(refreshToken);
        await DbContext.SaveChangesAsync();

        var command = new RefreshAccessTokenCommand
        {
            RefreshToken = "revoked-refresh-token"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The Refresh token is invalid or expired");
    }

    [Test]
    public async Task TestRefreshAccessTokenWithUserNotFoundShouldFail()
    {
        //Arrange
        var refreshToken = new RefreshToken
        {
            Token = "token-without-user",
            UserId = 999, // Non-existent user ID
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };
        await DbContext.RefreshTokens.AddAsync(refreshToken);
        await DbContext.SaveChangesAsync();

        var command = new RefreshAccessTokenCommand
        {
            RefreshToken = "token-without-user"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsFailure, Is.True);
        result.Error.Should().NotBeNull();
        result.Error!.Error.Message.Should().Contain("The User not found");
    }

    [Test]
    public async Task TestRefreshAccessTokenShouldRevokeOldTokenAndCreateNew()
    {
        //Arrange
        var user = new User
        {
            Name = "testuser",
            PasswordHash = "hashedpassword"
        };
        await DbContext.Users.AddAsync(user);
        await DbContext.SaveChangesAsync();

        var oldRefreshToken = new RefreshToken
        {
            Token = "old-refresh-token",
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };
        await DbContext.RefreshTokens.AddAsync(oldRefreshToken);
        await DbContext.SaveChangesAsync();

        var command = new RefreshAccessTokenCommand
        {
            RefreshToken = "old-refresh-token"
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        // Verify old token is revoked
        var revokedToken = await DbContext.RefreshTokens.FirstOrDefaultAsync(t => t.Id == oldRefreshToken.Id);
        revokedToken.Should().NotBeNull();
        revokedToken!.IsRevoked.Should().BeTrue();

        // Verify new token is created and not revoked
        var tokens = await DbContext.RefreshTokens.Where(t => t.UserId == user.Id).ToListAsync();
        tokens.Should().HaveCount(2);
        
        var newToken = tokens.FirstOrDefault(t => t.Id != oldRefreshToken.Id);
        newToken.Should().NotBeNull();
        newToken!.IsRevoked.Should().BeFalse();
        newToken.Token.Should().Be("fake-refresh-token");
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

