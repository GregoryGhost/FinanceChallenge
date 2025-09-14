namespace FinanceChallenge.API.Auth.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using FinanceChallenge.API.Auth.Shared;

using AuthService;

using FinanceChallenge.API.Auth.Shared.Models;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

public class AuthenticationService: AuthService.AuthServiceBase
{
    private readonly AppDbContext _dbContext;
    private readonly JwtSettings _jwtSettings;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthenticationService(AppDbContext dbContext, JwtSettings jwtSettings, IPasswordHasher<User> passwordHasher)
    {
        _dbContext = dbContext;
        _jwtSettings = jwtSettings;
        _passwordHasher = passwordHasher;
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
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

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
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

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
        var appDirectory = AppContext.BaseDirectory;
        var pemFilePath = Path.Combine(appDirectory, "certs", "aspnetapp.pem");
        var pem = await File.ReadAllTextAsync(pemFilePath);

        using var rsa = RSA.Create();
        rsa.ImportFromPem(pem.ToCharArray());
        var parameters = rsa.ExportParameters(false); //when it's false we will get only private key

        var rsaModulus = Base64UrlEncode(parameters.Modulus ?? throw new InvalidOperationException());
        var rsaExponent = Base64UrlEncode(parameters.Exponent ?? throw new InvalidOperationException());
        var jwks = new[]
        {
            new Jwk
            {
                Kty = "RSA",
                Kid = "my-key-id",
                Use = "sig",
                Alg = "RSA256",
                N = rsaModulus,
                E = rsaExponent,
                Crv = null,
                X = null,
                Y = null,
                K = null,
                Extras = null
            }
        };

        return new JwkSet
        {
            Keys = { jwks }
        };
    }
    
    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
                      .TrimEnd('=')
                      .Replace('+', '-')
                      .Replace('/', '_');
    }
}