namespace FinanceChallenge.API.Auth.Application.Tests.TestDoubles;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Domain.Authorization;

internal sealed class FakeJwkTokenService : IJwkTokenService
{
    private readonly TokenInfo _tokenInfo;
    private readonly IJwkInfo _jwkInfo;

    public FakeJwkTokenService(
        TokenInfo? tokenInfo = null,
        IJwkInfo? jwkInfo = null)
    {
        _tokenInfo = tokenInfo ?? new TokenInfo
        {
            AccessToken = "fake-access-token",
            RefreshToken = "fake-refresh-token",
            ExpiresIn = 3600
        };

        _jwkInfo = jwkInfo ?? new FakeJwkInfo
        {
            Exponent = "test-exponent",
            Modulus = "test-modulus"
        };
    }

    public Task<TokenInfo> GenerateTokenAsync(User user)
    {
        return Task.FromResult(_tokenInfo);
    }

    public Task<IJwkInfo> GetJwkAsync()
    {
        return Task.FromResult(_jwkInfo);
    }

    private sealed record FakeJwkInfo : IJwkInfo
    {
        public string Exponent { get; init; } = null!;

        public string Modulus { get; init; } = null!;
    }
}

