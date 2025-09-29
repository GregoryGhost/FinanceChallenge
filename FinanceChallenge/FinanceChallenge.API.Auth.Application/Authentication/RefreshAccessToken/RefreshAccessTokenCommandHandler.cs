namespace FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Application.Authentication.Common;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

using Grpc.Core;

using Microsoft.EntityFrameworkCore;

public interface IRefreshAccessTokenHandler : ICommandHandler<RefreshAccessTokenCommand, RefreshAccessTokenResponse> { }

internal class RefreshAccessTokenTokenHandler: IRefreshAccessTokenHandler
{
    private readonly IApplicationDbContext _dbContext;

    private readonly JwkService _jwkService;
    private readonly JwtSettings _jwtSettings;

    public RefreshAccessTokenTokenHandler(IApplicationDbContext dbContext, JwkService jwkService, JwtSettings jwtSettings)
    {
        _dbContext = dbContext;
        _jwkService = jwkService;
        _jwtSettings = jwtSettings;
    }
    public async Task<Result<RefreshAccessTokenResponse, IError<DomainError>>> HandleAsync(RefreshAccessTokenCommand tokenCommand, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(tokenCommand.RefreshToken))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "The Refresh token is required"));

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == tokenCommand.RefreshToken, cancellationToken: cancellationToken);

        if (storedToken == null)
            return Result.Failure<RefreshAccessTokenResponse, IError<DomainError>>(DomainError.Conflict("The Refresh token not found"));

        if (storedToken.IsRevoked || storedToken.ExpiresAt < DateTime.UtcNow)
            return Result.Failure<RefreshAccessTokenResponse, IError<DomainError>>(DomainError.Unauthenticated("The Refresh token is invalid or expired"));

        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == storedToken.UserId, cancellationToken: cancellationToken);
        if (user == null)
            return Result.Failure<RefreshAccessTokenResponse, IError<DomainError>>(DomainError.Conflict("The User not found"));
        
        var creds = await _jwkService.GetCredsAsync();

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Name),
            new Claim("user_id", user.Id.ToString())
        };

        var newJwt = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenLifetimeMinutes),
            signingCredentials: creds);

        var newAccessToken = new JwtSecurityTokenHandler().WriteToken(newJwt);
        
        storedToken.IsRevoked = true;
        var newRefreshToken = Guid.NewGuid().ToString();
        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Token = newRefreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RefreshAccessTokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = _jwtSettings.AccessTokenLifetimeMinutes * 60
        };
    }
}