namespace FinanceChallenge.API.Finance.Services;

using FinanceChallenge.API.Finance.Shared;using FinanceService;

using Google.Protobuf.WellKnownTypes;

using Grpc.Core;

public class CurrencyService: FinanceService.FinanceServiceBase
{
    private readonly AppDbContext _context;

    public CurrencyService(AppDbContext context)
    {
        _context = context;
    }
    
    /// <inheritdoc />
    public override async Task<GetUserCurrencyReply> GetUserCurrencies(GetUserCurrencyRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
    /// <inheritdoc />
    public override async Task<Empty> AddFavoriteCurrencyForUser(AddFavoriteCurrencyRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
    /// <inheritdoc />
    public override async Task<Empty> RemoveUserCurrencies(RemoveUserCurrenciesRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
    /// <inheritdoc />
    public override async Task<Currencies> GetCurrencies(Empty request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public override async Task<GetUserRatesReply> GetUserRates(GetUserRatesRequest request, ServerCallContext context)
    {
        throw new NotImplementedException();
    }
}