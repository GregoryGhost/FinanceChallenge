namespace FinanceChallenge.API.Finance.Services;

using CustomTypes;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Domain;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.Core.Infrastructure;

using FinanceService;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

using Microsoft.EntityFrameworkCore;

using Currency = FinanceService.Currency;

public class CurrencyService : FinanceService.FinanceServiceBase
{
    private readonly AppDbContext _context;
    private readonly IAddFavoriteCurrencyForUserHandler _addFavoriteCurrencyForUserHandler;
    private readonly Mapper _mapper;
    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    public CurrencyService(AppDbContext context)
    {
        _context = context;
    }

    public override async Task<Empty> AddFavoriteCurrencyForUser(AddFavoriteCurrencyRequest request, ServerCallContext context)
    {
        var command = _mapper.MapAddFavoriteCurrencyForUserCommand(request);
        var dto = await _addFavoriteCurrencyForUserHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);
        
        return new Empty();
    }

    public override async Task<Currencies> GetCurrencies(Empty request, ServerCallContext context)
    {
        var currencies = await _context.Currencies
                                       .Select(
                                           c => new Currency
                                           {
                                               Id = c.ExternalId.ToString(),
                                               Name = c.Name,
                                               Rate = new DecimalValue {Units = (long) c.Rate}
                                           })
                                       .ToListAsync();

        return new Currencies {Currencies_ = {currencies}};
    }

    public override async Task<GetUserCurrencyReply> GetUserCurrencies(GetUserCurrencyRequest request, ServerCallContext context)
    {
        var userId = Ulid.Parse(request.UserId);
        var userCurrencies = await _context.FavoriteUserCurrencies
                                           .Where(uc => uc.UserId == userId)
                                           .Join(
                                               _context.Currencies,
                                               uc => uc.CurrencyId,
                                               c => c.Id,
                                               (uc, c) => new Currency
                                               {
                                                   Id = c.Id.ToString(),
                                                   Name = c.Name,
                                                   Rate = new DecimalValue {Units = (long) c.Rate}
                                               })
                                           .ToListAsync();

        return new GetUserCurrencyReply {UserCurrencies = {userCurrencies}};
    }

    public override async Task<GetUserRatesReply> GetUserRates(GetUserRatesRequest request, ServerCallContext context)
    {
        var userId = Ulid.Parse(request.UserId);
        var rates = await _context.FavoriteUserCurrencies
                                  .Where(uc => uc.UserId == userId)
                                  .Join(
                                      _context.Currencies,
                                      uc => uc.CurrencyId,
                                      c => c.Id,
                                      (uc, c) => new Currency
                                      {
                                          Id = c.ExternalId.ToString(),
                                          Name = c.Name,
                                          Rate = new DecimalValue {Units = (long) c.Rate}
                                      })
                                  .ToListAsync();

        return new GetUserRatesReply {Currencies = {rates}};
    }

    public override async Task<Empty> RemoveUserCurrencies(RemoveUserCurrenciesRequest request, ServerCallContext context)
    {
        var idsToRemove = request.UserCurrencyIds.Select(Ulid.Parse);
        var currenciesToRemove = _context.Currencies.Where(c => idsToRemove.Contains(c.ExternalId)).Select(c => c.Id);
        var userId = Ulid.Parse(request.UserId);
        var records = await _context.FavoriteUserCurrencies
                                    .Where(uc => uc.UserId == userId && currenciesToRemove.Contains(uc.CurrencyId))
                                    .ToListAsync();

        _context.FavoriteUserCurrencies.RemoveRange(records);
        await _context.SaveChangesAsync();

        return new Empty();
    }
}