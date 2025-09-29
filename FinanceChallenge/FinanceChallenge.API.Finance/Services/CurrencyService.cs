namespace FinanceChallenge.API.Finance.Services;

using CustomTypes;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;
using FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;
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
    private readonly GetCurrenciesQuery _getCurrenciesEmptyQuery;
    private readonly IGetCurrenciesQueryHandler _getCurrenciesQueryHandler;
    private readonly IGetUserCurrenciesQueryHandler _getUserCurrenciesQueryHandler;
    private readonly IGetUserRatesQueryHandler _getUserRatesQueryHandler;
    private readonly IRemoveUserCurrenciesCommandHandler _removeUserCurrenciesCommandHandler;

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
        var dto = await _getCurrenciesQueryHandler.HandleAsync(_context, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapCurrencies(dto.Value);
        
        return new Currencies {Currencies_ = {response}};
    }

    public override async Task<GetUserCurrencyReply> GetUserCurrencies(GetUserCurrencyRequest request, ServerCallContext context)
    {
        var query = _mapper.MapGetUserCurrenciesQuery(request);
        var dto = await _getUserCurrenciesQueryHandler.HandleAsync(query, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapUserCurrencies(dto.Value);

        return response;
    }

    public override async Task<GetUserRatesReply> GetUserRates(GetUserRatesRequest request, ServerCallContext context)
    {
        var query = _mapper.MapGetUserRatesQuery(request);
        var dto = await _getUserRatesQueryHandler.HandleAsync(query, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapUserRates(dto.Value);

        return response;
    }

    public override async Task<Empty> RemoveUserCurrencies(RemoveUserCurrenciesRequest request, ServerCallContext context)
    {
        var command = _mapper.MapRemoveUserCurrenciesCommand(request);
        var dto = await _removeUserCurrenciesCommandHandler.HandleAsync(command, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);
        
        return new Empty();
    }
}