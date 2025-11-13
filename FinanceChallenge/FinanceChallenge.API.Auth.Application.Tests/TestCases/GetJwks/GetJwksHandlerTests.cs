namespace FinanceChallenge.API.Auth.Application.Tests.TestCases.GetJwks;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Services;

using FluentAssertions;

public class GetJwksHandlerTests
{
    private readonly IGetJwksQueryHandler _handler;

    public GetJwksHandlerTests()
    {
        var fakeJwkTokenService = new FakeJwkTokenService();
        _handler = new GetJwksQueryHandler(fakeJwkTokenService);
    }

    [Test]
    public async Task GetJwksQueryShouldSuccess()
    {
        //Arrange
        //There is no arrange for this case.

        //Act
        var query = new GetJwksQuery();

        var (isSuccess, _, actual) = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(isSuccess, Is.True);

        actual.Should().NotBeNull();
        actual.KeyUse.Should().NotBeEmpty();
        actual.KeyType.Should().NotBeEmpty();
        actual.KeyId.Should().NotBeEmpty();
        actual.CryptAlgorithm.Should().NotBeEmpty();
        actual.CryptExponent.Should().NotBeEmpty();
        actual.CryptModulus.Should().NotBeEmpty();
    }
}

internal class FakeJwkTokenService : IJwkTokenService
{
    public Task<TokenInfo> GenerateTokenAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<IJwkInfo> GetJwkAsync()
    {
        var info = new JwkService.JwkInfo
        {
            Exponent = "test-exponent",
            Modulus = "test-modulus",
            SigningCredentials = null!,
        };

        return Task.FromResult<IJwkInfo>(info);
    }
}