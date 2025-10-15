namespace FinanceChallenge.API.Auth.Infrastructure.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.API.Auth.Infrastructure.Configurations;

internal sealed class JwkTokenService: IJwkTokenService
{
    private readonly JwkService _jwkService;
    
    private readonly JwtSettings _jwtSettings;

    public JwkTokenService(JwkService jwkService, JwtSettings jwtSettings)
    {
        _jwkService = jwkService;
        _jwtSettings = jwtSettings;
    }

    /// <inheritdoc />
    public async Task<TokenInfo> GenerateTokenAsync(User user)
    {
        var creds = await _jwkService.GetCredsAsync();

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Name),
            new Claim("user_id", user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenLifetimeMinutes),
            signingCredentials: creds);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        var refreshToken = Guid.NewGuid().ToString();
        
        return new TokenInfo
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = _jwtSettings.AccessTokenLifetimeMinutes * 60
        };
    }

    /// <inheritdoc />
    public async Task<IJwkInfo> GetJwkAsync()
    {
        return await _jwkService.GetJwkAsync();
    }
}