namespace FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;

using FinanceChallenge.Application.Core.Abstractions.Messaging;

public record GetUserCurrenciesQuery : IQuery<GetUserCurrenciesResponse>
{
    public Ulid UserId { get; init; }
}