namespace FinanceChallenge.Core.Abstractions.Messaging;

using CSharpFunctionalExtensions;

using FinanceChallenge.Core.Abstractions.Infrastructure;

public interface IQueryHandler<in TQuery, TResponse, TError>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse, IError<TError>>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}

public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse, IError<DomainError>>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}