namespace FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

using FinanceChallenge.Application.Core.Abstractions.Messaging;

public record RemoveUserCurrenciesCommand : ICommand
{
    public IEnumerable<Ulid> UserCurrencyIds { get; init; } = Array.Empty<Ulid>();

    public Ulid UserId { get; init; }
}