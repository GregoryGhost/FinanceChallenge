namespace FinanceChallenge.Core.Abstractions.Application.Messaging;

using CSharpFunctionalExtensions;

using FinanceChallenge.Core.Abstractions.Infrastructure;

public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    Task<UnitResult<IError<DomainError>>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse, IError<DomainError>>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
