namespace FinanceChallenge.API.Finance.Application.Abstractions.Dtos;

public record CurrencyDto
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required decimal Rate { get; init; }
}