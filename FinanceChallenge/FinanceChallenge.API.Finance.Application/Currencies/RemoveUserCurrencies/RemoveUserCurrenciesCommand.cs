namespace FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record RemoveUserCurrenciesCommand : ICommand<RemoveUserCurrenciesResponse>
{
    public IEnumerable<Ulid> UserCurrencyIds { get; init; } = Array.Empty<Ulid>();

    public Ulid UserId { get; init; }
}