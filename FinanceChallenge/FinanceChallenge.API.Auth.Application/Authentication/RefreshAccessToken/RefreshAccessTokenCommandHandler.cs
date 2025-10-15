namespace FinanceChallenge.API.Auth.Application.Authentication.RefreshAccessToken;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.EntityFrameworkCore;

public interface IRefreshAccessTokenHandler : ICommandHandler<RefreshAccessTokenCommand, RefreshAccessTokenResponse> { }

internal class RefreshAccessTokenTokenHandler: IRefreshAccessTokenHandler
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IJwkTokenService _jwkTokenService;

    public RefreshAccessTokenTokenHandler(IApplicationDbContext dbContext, IJwkTokenService jwkTokenService)
    {
        _dbContext = dbContext;
        _jwkTokenService = jwkTokenService;
    }
    public async Task<Result<RefreshAccessTokenResponse, IError<DomainError>>> HandleAsync(RefreshAccessTokenCommand tokenCommand, CancellationToken cancellationToken)
    {
        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == tokenCommand.RefreshToken, cancellationToken: cancellationToken);

        if (storedToken == null)
            return Result.Failure<RefreshAccessTokenResponse, IError<DomainError>>(DomainError.Conflict("The Refresh token not found"));

        if (storedToken.IsRevoked || storedToken.ExpiresAt < DateTime.UtcNow)
            return Result.Failure<RefreshAccessTokenResponse, IError<DomainError>>(DomainError.Unauthenticated("The Refresh token is invalid or expired"));

        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == storedToken.UserId, cancellationToken: cancellationToken);
        if (user == null)
            return Result.Failure<RefreshAccessTokenResponse, IError<DomainError>>(DomainError.Conflict("The User not found"));
        
        var tokenInfo = await _jwkTokenService.GenerateTokenAsync(user);
        
        storedToken.IsRevoked = true;
        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Token = tokenInfo.RefreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RefreshAccessTokenResponse
        {
            AccessToken = tokenInfo.AccessToken,
            ExpiresIn = tokenInfo.ExpiresIn,
            RefreshToken = tokenInfo.RefreshToken
        };
    }
}