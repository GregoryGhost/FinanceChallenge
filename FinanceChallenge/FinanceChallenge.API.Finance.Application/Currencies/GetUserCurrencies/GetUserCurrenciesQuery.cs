namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record GetUserCurrenciesQuery : IQuery<GetUserCurrenciesResponse>
{
    public Ulid UserId { get; init; }
}