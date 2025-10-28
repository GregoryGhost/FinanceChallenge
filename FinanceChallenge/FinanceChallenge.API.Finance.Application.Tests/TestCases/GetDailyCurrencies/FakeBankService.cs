namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.GetDailyCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;

internal sealed class FakeBankService : IBankService
{
    private readonly IValCurs _rates;

    public FakeBankService(IValCurs sourceRates)
    {
        _rates = sourceRates;
    }

    public Task<IValCurs> GetExchangeRatesAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_rates);
    }
}