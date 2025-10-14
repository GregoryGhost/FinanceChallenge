namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;

using FinanceChallenge.Application.Core.Abstractions.Messaging;

public record GetUserRatesQuery : IQuery<GetUserRatesResponse>
{
    public Ulid UserId { get; init; }
}