namespace FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;

using FinanceChallenge.API.Auth.Domain.Authorization;

public interface IJwkTokenService
{
    Task<TokenInfo> GenerateTokenAsync(User user);

    Task<IJwkInfo> GetJwkAsync();
}