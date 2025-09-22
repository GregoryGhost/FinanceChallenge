namespace FinanceChallenge.Core.Abstractions.Infrastructure;

public class DomainError(string message, ErrorType errorType)
{
    public string Message { get; } = message;

    public ErrorType Type { get; } = errorType;

    public static DomainError Failure(string message) =>
        new(message, ErrorType.Failure);

    public static DomainError NotFound(string message) =>
        new(message, ErrorType.NotFound);

    public static DomainError Problem(string message) =>
        new(message, ErrorType.Problem);

    public static DomainError Conflict(string message) =>
        new(message, ErrorType.Conflict);    
    public static DomainError Unauthenticated(string message) =>
        new(message, ErrorType.Unauthenticated);
    
    public static DomainError Validation(string message) =>
        new(message, ErrorType.Validation);
}