namespace FinanceChallenge.API.Finance.Services;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;
using FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;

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

    public GetUserCurrenciesQuery MapGetUserCurrenciesQuery(GetUserCurrencyRequest request)
    {
        throw new NotImplementedException();
    }

    public GetUserCurrencyReply MapUserCurrencies(GetUserCurrenciesResponse dtoValue)
    {
        throw new NotImplementedException();
    }

    public GetUserRatesQuery MapGetUserRatesQuery(GetUserRatesRequest request)
    {
        throw new NotImplementedException();
    }

    public GetUserRatesReply MapUserRates(GetUserRatesResponse dtoValue)
    {
        throw new NotImplementedException();
    }

    public RemoveUserCurrenciesCommand MapRemoveUserCurrenciesCommand(RemoveUserCurrenciesRequest request)
    {
        // var idsToRemove = request.UserCurrencyIds.Select(Ulid.Parse);
        throw new NotImplementedException();
    }
}