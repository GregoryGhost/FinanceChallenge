namespace FinanceChallenge.Core.Abstractions.Infrastructure;

using CSharpFunctionalExtensions;

public interface ICustomResultsHandler<in TError, out TOut>
{
    TOut MatchProblem(IError<TError> error);
}