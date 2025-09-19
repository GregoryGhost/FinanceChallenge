namespace FinanceChallenge.API.Auth.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using FinanceChallenge.API.Auth.Domain;

using AuthService;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Application.Authentication.Common;
using FinanceChallenge.API.Auth.Application.Authentication.GetJwks;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Core.Infrastructure;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public class AuthenticationService: AuthService.AuthServiceBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly JwtSettings _jwtSettings;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwkService _jwkService;
    private readonly IGetJwksHandler _getJwksHandler;
    private readonly Mapper _mapper;

    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    private readonly GetJwksQuery _getJwksEmptyQuery;

    public AuthenticationService(IApplicationDbContext dbContext, JwtSettings jwtSettings, IPasswordHasher<User> passwordHasher, JwkService jwkService)
    {
        _dbContext = dbContext;
        _jwtSettings = jwtSettings;
        _passwordHasher = passwordHasher;
        _jwkService = jwkService;
        _getJwksEmptyQuery = new GetJwksQuery();
    }

    /// <inheritdoc />
    public override async Task<Empty> RegisterUser(RegisterUserRequest request, ServerCallContext context)
    {
        var name = request.Name;
        var password = request.Password;
        if (await _dbContext.Users.AnyAsync(u => u.Name == name))
        {
            throw new InvalidOperationException("Пользователь с таким именем уже существует.");
        }
        
        var user = new User
        {
            Name = name,
            PasswordHash = string.Empty,
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        return new Empty();
    }

    /// <inheritdoc />
    public override async Task<LoginResponse> Login(LoginRequest request, ServerCallContext context)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Name == request.Name);
        if (user == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid username or password"));
        }
        var isWrongPassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed;
        if (isWrongPassword)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid username or password"));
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

        await _dbContext.SaveChangesAsync();

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = _jwtSettings.AccessTokenLifetimeMinutes * 60
        };
    }
    
    /// <inheritdoc />
    public override async Task<RefreshTokenResponse> RefreshAccessToken(RefreshTokenRequest request, ServerCallContext context)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Refresh token is required"));

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken);

        if (storedToken == null)
            throw new RpcException(new Status(StatusCode.NotFound, "Refresh token not found"));

        if (storedToken.IsRevoked || storedToken.ExpiresAt < DateTime.UtcNow)
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Refresh token is invalid or expired"));

        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Id == storedToken.UserId);
        if (user == null)
            throw new RpcException(new Status(StatusCode.NotFound, "User not found"));
        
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

        await _dbContext.SaveChangesAsync();

        return new RefreshTokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpiresIn = _jwtSettings.AccessTokenLifetimeMinutes * 60
        };
    }

    /// <inheritdoc />
    public override async Task<Empty> Logout(LogoutRequest request, ServerCallContext context)
    {
        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Refresh token is required"));
        }

        var token = _dbContext.RefreshTokens.FirstOrDefault(t => t.Token == request.RefreshToken);

        if (token == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Refresh token not found"));
        }

        if (token.IsRevoked)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, "Token already revoked"));
        }

        token.IsRevoked = true;
        await _dbContext.SaveChangesAsync();

        return new Empty();
    }

    /// <inheritdoc />
    public override async Task<JwkSet> GetJwks(Empty request, ServerCallContext context)
    {
        var dto = await _getJwksHandler.HandleAsync(_getJwksEmptyQuery, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapJwks(dto.Value);
        
        return response;
    }
}