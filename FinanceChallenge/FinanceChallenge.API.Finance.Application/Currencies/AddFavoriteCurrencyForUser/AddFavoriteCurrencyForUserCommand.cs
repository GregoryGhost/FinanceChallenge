namespace FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;

using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record AddFavoriteCurrencyForUserCommand : ICommand<AddFavoriteCurrencyForUserResponse>
{
    public string UserId { get; init; } = null!;

    public string[] CurrencyIds { get; init; } = null!;
}