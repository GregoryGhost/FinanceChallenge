namespace FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.Core.Abstractions.Application.Messaging;

public record SyncCurrenciesCommand : ICommand
{
    public IReadOnlyCollection<CurrencyDto> Currencies { get; init; } = Array.Empty<CurrencyDto>();
}