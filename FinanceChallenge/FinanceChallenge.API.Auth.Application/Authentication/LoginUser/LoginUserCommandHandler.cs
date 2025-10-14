namespace FinanceChallenge.API.Auth.Application.Authentication.LoginUser;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Application.Authentication.Common;
using FinanceChallenge.API.Auth.Domain;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public interface ILoginUserCommandHandler: ICommandHandler<LoginUserCommand, LoginUserResponse>;

internal sealed class LoginUserCommandHandler: ILoginUserCommandHandler
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;

    private readonly JwkService _jwkService;
    private readonly JwtSettings _jwtSettings;

    public LoginUserCommandHandler(IApplicationDbContext dbContext, IPasswordHasher<User> passwordHasher, JwkService jwkService, JwtSettings jwtSettings)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwkService = jwkService;
        _jwtSettings = jwtSettings;
    }

    public async Task<Result<LoginUserResponse, IError<DomainError>>> HandleAsync(LoginUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Name == command.Name, cancellationToken: cancellationToken);
        if (user == null)
        {
            return Result.Failure<LoginUserResponse, IError<DomainError>>(DomainError.Unauthenticated("Invalid username or password"));
        }
        var isWrongPassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, command.Password) == PasswordVerificationResult.Failed;
        if (isWrongPassword)
        {
            return Result.Failure<LoginUserResponse, IError<DomainError>>(DomainError.Unauthenticated("Invalid username or password"));
        }
        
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

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new LoginUserResponse
        {
            AccessToken = accessToken,
            ExpiresIn = _jwtSettings.AccessTokenLifetimeMinutes * 60,
            RefreshToken = refreshToken
        };
    }
}