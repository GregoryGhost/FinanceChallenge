namespace FinanceChallenge.Core.Abstractions.Messaging;

using CSharpFunctionalExtensions;

using FinanceChallenge.Core.Abstractions.Infrastructure;

public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand, TResponse, TError>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse, IError<TError>>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse, IError<DomainError>>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
