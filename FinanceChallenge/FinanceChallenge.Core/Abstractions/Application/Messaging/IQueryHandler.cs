namespace FinanceChallenge.Core.Abstractions.Application.Messaging;

using CSharpFunctionalExtensions;

using FinanceChallenge.Core.Abstractions.Infrastructure;

public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse, IError<DomainError>>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}