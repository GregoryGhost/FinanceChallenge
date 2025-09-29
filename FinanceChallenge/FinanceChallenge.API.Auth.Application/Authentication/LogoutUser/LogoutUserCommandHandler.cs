namespace FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

public interface ILogoutUserCommandHandler: ICommandHandler<LogoutUserCommand, LogoutUserResponse>;

internal class LogoutUserCommandHandler: ILogoutUserCommandHandler
{
    private readonly IApplicationDbContext _dbContext;

    public LogoutUserCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<Result<LogoutUserResponse, IError<DomainError>>> HandleAsync(LogoutUserCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.RefreshToken))
        {
            return Result.Failure<LogoutUserResponse, IError<DomainError>>(DomainError.Validation("The Refresh token is required"));
        }

        var token = _dbContext.RefreshTokens.FirstOrDefault(t => t.Token == command.RefreshToken);

        if (token == null)
        {
            return Result.Failure<LogoutUserResponse, IError<DomainError>>(DomainError.NotFound("The Refresh token not foun"));
        }

        if (token.IsRevoked)
        {
            return Result.Failure<LogoutUserResponse, IError<DomainError>>(DomainError.Problem("The Token already revoked"));
        }

        token.IsRevoked = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}