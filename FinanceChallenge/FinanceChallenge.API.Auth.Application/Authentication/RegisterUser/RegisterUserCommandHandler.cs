namespace FinanceChallenge.API.Auth.Application.Authentication.RegisterUser;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Auth.Application.Abstractions.Data;
using FinanceChallenge.API.Auth.Domain.Authorization;
using FinanceChallenge.Core.Abstractions.Application.Messaging;
using FinanceChallenge.Core.Abstractions.Infrastructure;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public interface IRegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, RegisterUserResponse>;

internal sealed class RegisterUserCommandHandler: IRegisterUserCommandHandler
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;

    public RegisterUserCommandHandler(IApplicationDbContext dbContext, IPasswordHasher<User> passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<RegisterUserResponse, IError<DomainError>>> HandleAsync(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var name = command.Name;
        var password = command.Password;
        var doesUserExistsAlready = await _dbContext.Users.AnyAsync(u => u.Name == name, cancellationToken: cancellationToken);
        if (doesUserExistsAlready)
        {
            return Result.Failure<RegisterUserResponse, IError<DomainError>>(DomainError.Conflict("A user with the same name already exists"));
        }
        
        var user = new User
        {
            Name = name,
            PasswordHash = string.Empty,
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, password);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}