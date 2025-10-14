namespace FinanceChallenge.API.Finance.Presentation.Services;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;
using FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;
using FinanceChallenge.Infrastructure.Core.Implementations;

using FinanceService;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

public class CurrencyService : FinanceService.FinanceServiceBase
{
    private readonly IAddFavoriteCurrencyForUserHandler _addFavoriteCurrencyForUserHandler;

    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    private readonly GetCurrenciesQuery _getCurrenciesEmptyQuery;

    private readonly IGetCurrenciesQueryHandler _getCurrenciesQueryHandler;

    private readonly IGetUserCurrenciesQueryHandler _getUserCurrenciesQueryHandler;

    private readonly IGetUserRatesQueryHandler _getUserRatesQueryHandler;

    private readonly Mapper _mapper;

    private readonly IRemoveUserCurrenciesCommandHandler _removeUserCurrenciesCommandHandler;

    public CurrencyService(IAddFavoriteCurrencyForUserHandler addFavoriteCurrencyForUserHandler, Mapper mapper,
        IGrpcCustomResultsHandler customResultsHandler, IGetCurrenciesQueryHandler getCurrenciesQueryHandler,
        IGetUserCurrenciesQueryHandler getUserCurrenciesQueryHandler, IGetUserRatesQueryHandler getUserRatesQueryHandler,
        IRemoveUserCurrenciesCommandHandler removeUserCurrenciesCommandHandler)
    {
        _addFavoriteCurrencyForUserHandler = addFavoriteCurrencyForUserHandler;
        _mapper = mapper;
        _customResultsHandler = customResultsHandler;
        _getCurrenciesQueryHandler = getCurrenciesQueryHandler;
        _getUserCurrenciesQueryHandler = getUserCurrenciesQueryHandler;
        _getUserRatesQueryHandler = getUserRatesQueryHandler;
        _removeUserCurrenciesCommandHandler = removeUserCurrenciesCommandHandler;
        _getCurrenciesEmptyQuery = new GetCurrenciesQuery();
    }

    public override async Task<Empty> AddFavoriteCurrencyForUser(AddFavoriteCurrencyRequest request, ServerCallContext context)
    {
        var command = _mapper.MapAddFavoriteCurrencyForUserCommand(request);
        if (command.IsFailure)
            throw _customResultsHandler.MatchProblem(command.Error);
        
        var dto = await _addFavoriteCurrencyForUserHandler.HandleAsync(command.Value, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        return new Empty();
    }

    public override async Task<Currencies> GetCurrencies(Empty request, ServerCallContext context)
    {
        var dto = await _getCurrenciesQueryHandler.HandleAsync(_getCurrenciesEmptyQuery, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapCurrencies(dto.Value);

        return response;
    }

    public override async Task<GetUserCurrencyReply> GetUserCurrencies(GetUserCurrencyRequest request, ServerCallContext context)
    {
        var query = _mapper.MapGetUserCurrenciesQuery(request);
        if (query.IsFailure)
            throw _customResultsHandler.MatchProblem(query.Error);
        
        var dto = await _getUserCurrenciesQueryHandler.HandleAsync(query.Value, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapUserCurrencies(dto.Value);

        return response;
    }

    public override async Task<GetUserRatesReply> GetUserRates(GetUserRatesRequest request, ServerCallContext context)
    {
        var query = _mapper.MapGetUserRatesQuery(request);
        if (query.IsFailure)
            throw _customResultsHandler.MatchProblem(query.Error);
        
        var dto = await _getUserRatesQueryHandler.HandleAsync(query.Value, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        var response = _mapper.MapUserRates(dto.Value);

        return response;
    }

    public override async Task<Empty> RemoveUserCurrencies(RemoveUserCurrenciesRequest request, ServerCallContext context)
    {
        var command = _mapper.MapRemoveUserCurrenciesCommand(request);
        if (command.IsFailure)
            throw _customResultsHandler.MatchProblem(command.Error);
        
        var dto = await _removeUserCurrenciesCommandHandler.HandleAsync(command.Value, context.CancellationToken);
        if (dto.IsFailure)
            throw _customResultsHandler.MatchProblem(dto.Error);

        return new Empty();
    }
}