namespace FinanceChallenge.API.Finance.Presentation.Services;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;
using FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Infrastructure.Core.Implementations;
using FinanceChallenge.Infrastructure.Core.Implementations.Extentions;

using FinanceService;

public sealed class Mapper
{
    public Result<AddFavoriteCurrencyForUserCommand, IEnumerable<IError<DomainError>>> MapAddFavoriteCurrencyForUserCommand(AddFavoriteCurrencyRequest request)
    {
        var userId = ParseUserId(request.UserId);
        var currencyIdsResult= ParseUserCurrencyIds(request.CurrencyIds);
        
        // ReSharper disable once InvertIf
        if (userId.IsFailure || currencyIdsResult.IsFailure)
        {
            var errors = new List<IError<DomainError>>();
            
            if (userId.IsFailure)
                errors.Add(userId.Error);
            if (currencyIdsResult.IsFailure)
                errors.Add(currencyIdsResult.Error);

            return errors;
        }
        
        return new AddFavoriteCurrencyForUserCommand
        {
            UserId = userId.Value,
            CurrencyIds = currencyIdsResult.Value,
        };
    }

    public Currencies MapCurrencies(GetCurrenciesResponse dto)
    {
        var currencies = dto.Currencies.Select(x => new Currency
        {
            Id = x.Id,
            Name = x.Name,
            Rate = x.Rate
        }).ToArray();

        return new Currencies {Currencies_ = { currencies }};
    }

    public Result<GetUserCurrenciesQuery, IError<DomainError>> MapGetUserCurrenciesQuery(GetUserCurrencyRequest request)
    {
        var userId = ParseUserId(request.UserId);
        
        if (userId.IsFailure)
            return Result.Failure<GetUserCurrenciesQuery, IError<DomainError>>(userId.Error);
        
        return new GetUserCurrenciesQuery
        {
            UserId = userId.Value,
        };
    }

    public GetUserCurrencyReply MapUserCurrencies(GetUserCurrenciesResponse dto)
    {
        var userCurrencies = dto.UserCurrencies.Select(x => new Currency
        {
            Id = x.Id,
            Name = x.Name,
            Rate = x.Rate
        }).ToArray();
        
        return new GetUserCurrencyReply
        {
            UserCurrencies = { userCurrencies }
        };
    }

    public Result<GetUserRatesQuery, IError<DomainError>> MapGetUserRatesQuery(GetUserRatesRequest request)
    {
        var userId = ParseUserId(request.UserId);

        if (userId.IsFailure)
            return Result.Failure<GetUserRatesQuery, IError<DomainError>>(userId.Error);
        
        return new GetUserRatesQuery
        {
            UserId = userId.Value,
        };
    }

    public GetUserRatesReply MapUserRates(GetUserRatesResponse dto)
    {
        var currencies = dto.Rates.Select(x => new Currency
        {
            Id = x.Id,
            Name = x.Name,
            Rate = x.Rate
        }).ToArray();
        
        return new GetUserRatesReply
        {
            Currencies = { currencies }
        };
    }

    public Result<RemoveUserCurrenciesCommand, IEnumerable<IError<DomainError>>> MapRemoveUserCurrenciesCommand(RemoveUserCurrenciesRequest request)
    {
        var userId = ParseUserId(request.UserId);
        var currencyIdsResult= ParseUserCurrencyIds(request.UserCurrencyIds);
        
        // ReSharper disable once InvertIf
        if (userId.IsFailure || currencyIdsResult.IsFailure)
        {
            var errors = new List<IError<DomainError>>();
            
            if (userId.IsFailure)
                errors.Add(userId.Error);
            if (currencyIdsResult.IsFailure)
                errors.Add(currencyIdsResult.Error);

            return errors;
        }
        
        return new RemoveUserCurrenciesCommand
        {
            UserId = userId.Value,
            UserCurrencyIds = currencyIdsResult.Value,
        };
    }

    private static Result<Ulid, IError<DomainError>> ParseUserId(string userId)
    {
        return userId.ParseUlid().ToResult(DomainError.Validation("Invalid format of an user id"));
    }

    private static Result<IEnumerable<Ulid>, IError<DomainError>> ParseUserCurrencyIds(IEnumerable<string> userCurrencyIds)
    {
        return userCurrencyIds.ParseUlids()
                              .MapError(
                                  error =>
                                  {
                                      var invalidIds = error.ToArray();
                                      var formattedError = DomainError.Validation($"Invalid format of some ids: {invalidIds}");
            
                                      return formattedError;
                                  });
    }
}