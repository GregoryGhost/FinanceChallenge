namespace FinanceChallenge.Core.Abstractions.Messaging;

using CSharpFunctionalExtensions;

public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
