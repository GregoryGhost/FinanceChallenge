namespace FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record AddFavoriteCurrencyForUserCommand : ICommand
{
    public Ulid UserId { get; init; }

    public IEnumerable<Ulid> CurrencyIds { get; init; } = Array.Empty<Ulid>();
}