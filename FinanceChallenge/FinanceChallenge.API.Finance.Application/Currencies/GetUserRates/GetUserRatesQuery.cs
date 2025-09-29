namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record GetUserRatesQuery : IQuery<GetUserRatesResponse>
{
    public Ulid UserId { get; init; }
}