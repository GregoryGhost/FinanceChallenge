namespace FinanceChallenge.API.Auth.Application.Authentication.LogoutUser;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

public interface ILogoutUserCommandHandler : ICommandHandler<LogoutUserCommand>;

internal class LogoutUserCommandHandler : ILogoutUserCommandHandler
{
    private readonly IApplicationDbContext _dbContext;

    public LogoutUserCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UnitResult<IError<DomainError>>> HandleAsync(LogoutUserCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(command.RefreshToken))
            return UnitResult.Failure(DomainError.Validation("The Refresh token is required"));

        var token = _dbContext.RefreshTokens.FirstOrDefault(t => t.Token == command.RefreshToken);

        if (token == null)
            return UnitResult.Failure(DomainError.NotFound("The Refresh token not found"));

        if (token.IsRevoked)
            return UnitResult.Failure(DomainError.Problem("The Token already revoked"));

        token.IsRevoked = true;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return UnitResult.Success<IError<DomainError>>();
    }
}