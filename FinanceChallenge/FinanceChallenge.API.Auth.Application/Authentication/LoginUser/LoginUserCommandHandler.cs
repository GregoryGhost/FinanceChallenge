namespace FinanceChallenge.API.Auth.Application.Authentication.LoginUser;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Application.Abstractions.Services.JwkTokenService;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public interface ILoginUserCommandHandler : ICommandHandler<LoginUserCommand, LoginUserResponse>;

internal sealed class LoginUserCommandHandler : ILoginUserCommandHandler
{
    private readonly IApplicationDbContext _dbContext;

    private readonly IJwkTokenService _jwkTokenService;

    private readonly IPasswordHasher<User> _passwordHasher;

    public LoginUserCommandHandler(IApplicationDbContext dbContext, IPasswordHasher<User> passwordHasher,
        IJwkTokenService jwkTokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwkTokenService = jwkTokenService;
    }

    public async Task<Result<LoginUserResponse, IError<DomainError>>> HandleAsync(LoginUserCommand command,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Name == command.Name, cancellationToken);
        if (user == null)
            return Result.Failure<LoginUserResponse, IError<DomainError>>(
                DomainError.Unauthenticated("Invalid username or password"));
        var isWrongPassword = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, command.Password) ==
                              PasswordVerificationResult.Failed;
        if (isWrongPassword)
            return Result.Failure<LoginUserResponse, IError<DomainError>>(
                DomainError.Unauthenticated("Invalid username or password"));

        var tokenInfo = await _jwkTokenService.GenerateTokenAsync(user);

        _dbContext.RefreshTokens.Add(
            new RefreshToken
            {
                Token = tokenInfo.RefreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            });

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new LoginUserResponse
        {
            AccessToken = tokenInfo.AccessToken,
            ExpiresIn = tokenInfo.ExpiresIn,
            RefreshToken = tokenInfo.RefreshToken
        };
    }
}