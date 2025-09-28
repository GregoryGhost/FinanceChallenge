namespace FinanceChallenge.API.Finance.Services;

using FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;
using FinanceChallenge.Core.Infrastructure;

using TickerQ.Utilities.Base;

public class CurrencySyncJob
{
    private readonly IGrpcCustomResultsHandler _customResultsHandler;

    private readonly IGetDailyCurrenciesHandler _getDailyCurrenciesHandler;

    private readonly ISyncCurrenciesHandler _syncCurrenciesHandler;

    public CurrencySyncJob(IGetDailyCurrenciesHandler getDailyCurrenciesHandler, ISyncCurrenciesHandler syncCurrenciesHandler,
        IGrpcCustomResultsHandler customResultsHandler)
    {
        _getDailyCurrenciesHandler = getDailyCurrenciesHandler;
        _syncCurrenciesHandler = syncCurrenciesHandler;
        _customResultsHandler = customResultsHandler;
    }

    /// <summary>
    ///     Run a synchronization CRON task for getting some relevant currencies every hour.
    /// </summary>
    [TickerFunction("CurrencySyncJob", "0 * * * *")]
    public async Task RunSynchronizationAsync()
    {
        var empty = new GetUserCurrenciesQuery();
        var dtos = await _getDailyCurrenciesHandler.HandleAsync(empty, CancellationToken.None);

        if (dtos.IsFailure)
            throw _customResultsHandler.MatchProblem(dtos.Error);

        var syncingCurrencies = new SyncCurrenciesCommand
        {
            Currencies = dtos.Value.Currencies
        };
        await _syncCurrenciesHandler.HandleAsync(syncingCurrencies, CancellationToken.None);
    }
}