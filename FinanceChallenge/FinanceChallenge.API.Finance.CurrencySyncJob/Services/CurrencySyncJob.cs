namespace FinanceChallenge.API.Finance.CurrencySyncJob.Services;

using FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;
using FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;

using TickerQ.Utilities.Base;

public class CurrencySyncJob
{
    private readonly GetDailyCurrenciesQuery _getDailyCurrenciesEmptyQuery;

    private readonly IGetDailyCurrenciesQueryHandler _getDailyCurrenciesQueryHandler;

    private readonly ISyncCurrenciesCommandHandler _syncCurrenciesCommandHandler;

    public CurrencySyncJob(IGetDailyCurrenciesQueryHandler getDailyCurrenciesQueryHandler,
        ISyncCurrenciesCommandHandler syncCurrenciesCommandHandler)
    {
        _getDailyCurrenciesQueryHandler = getDailyCurrenciesQueryHandler;
        _syncCurrenciesCommandHandler = syncCurrenciesCommandHandler;
        _getDailyCurrenciesEmptyQuery = new GetDailyCurrenciesQuery();
    }

    /// <summary>
    ///     Run a synchronization CRON task for getting some relevant currencies every hour.
    /// </summary>
    [TickerFunction("CurrencySyncJob", "0 * * * *")]
    public async Task RunSynchronizationAsync(CancellationToken cancellationToken)
    {
        var dailyCurrenciesResult = await _getDailyCurrenciesQueryHandler.HandleAsync(
            _getDailyCurrenciesEmptyQuery,
            cancellationToken);

        if (dailyCurrenciesResult.IsSuccess)
        {
            var syncingCurrencies = new SyncCurrenciesCommand
            {
                Currencies = dailyCurrenciesResult.Value.Currencies
            };
            await _syncCurrenciesCommandHandler.HandleAsync(syncingCurrencies, cancellationToken);
        }
    }
}