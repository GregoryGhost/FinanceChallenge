namespace FinanceChallenge.API.Finance.Services;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;

using FinanceService;

internal sealed class Mapper
{
    public AddFavoriteCurrencyForUserCommand MapAddFavoriteCurrencyForUserCommand(AddFavoriteCurrencyRequest request)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Currency> MapCurrencies(GetCurrenciesResponse dtoValue)
    {
        throw new NotImplementedException();
    }
}