namespace FinanceChallenge.API.Finance.Services;

using FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;
using FinanceChallenge.Core.Infrastructure;

using TickerQ.Utilities.Base;

public class CurrencySyncJob
{
    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    private readonly IGetDailyCurrenciesQueryHandler _getDailyCurrenciesQueryHandler;

    private readonly ISyncCurrenciesCommandHandler _syncCurrenciesCommandHandler;

    public CurrencySyncJob(IGetDailyCurrenciesQueryHandler getDailyCurrenciesQueryHandler, ISyncCurrenciesCommandHandler syncCurrenciesCommandHandler,
        IGrpcCustomResultsHandler customResultsHandler)
    {
        _getDailyCurrenciesQueryHandler = getDailyCurrenciesQueryHandler;
        _syncCurrenciesCommandHandler = syncCurrenciesCommandHandler;
        _customResultsHandler = customResultsHandler;
    }

    /// <summary>
    ///     Run a synchronization CRON task for getting some relevant currencies every hour.
    /// </summary>
    [TickerFunction("CurrencySyncJob", "0 * * * *")]
    public async Task RunSynchronizationAsync()
    {
        var empty = new GetUserCurrenciesQuery();
        var dtos = await _getDailyCurrenciesQueryHandler.HandleAsync(empty, CancellationToken.None);

        if (dtos.IsFailure)
            throw _customResultsHandler.MatchProblem(dtos.Error);

        var syncingCurrencies = new SyncCurrenciesCommand
        {
            Currencies = dtos.Value.Currencies
        };
        await _syncCurrenciesCommandHandler.HandleAsync(syncingCurrencies, CancellationToken.None);
    }
}