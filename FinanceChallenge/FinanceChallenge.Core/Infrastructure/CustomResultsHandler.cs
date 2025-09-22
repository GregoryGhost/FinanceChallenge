namespace FinanceChallenge.Core.Infrastructure;

using CSharpFunctionalExtensions;

using FinanceChallenge.Core.Abstractions.Infrastructure;

using Grpc.Core;

public interface IGrpcCustomResultsHandler: ICustomResultsHandler<DomainError, RpcException>;

internal sealed class CustomResultsHandler : IGrpcCustomResultsHandler
{
    public RpcException MatchProblem(IError<DomainError> error)
    {
        return error.Error.Type switch {
            ErrorType.Validation => new RpcException(new Status(StatusCode.InvalidArgument, error.Error.Message)),
            ErrorType.Problem => new RpcException(new Status(StatusCode.FailedPrecondition, error.Error.Message)),
            ErrorType.NotFound => new RpcException(new Status(StatusCode.NotFound, error.Error.Message)),
            ErrorType.Conflict => new RpcException(new Status(StatusCode.AlreadyExists, error.Error.Message)),
            ErrorType.Unauthenticated => new RpcException(new Status(StatusCode.Unauthenticated, error.Error.Message)),
            ErrorType.Failure or _ => new RpcException(new Status(StatusCode.Internal, "Server failure"))
        };
    }
}