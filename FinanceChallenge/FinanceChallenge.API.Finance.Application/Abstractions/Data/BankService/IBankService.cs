namespace FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;

public interface IBankService
{
    Task<IValCurs> GetExchangeRatesAsync(CancellationToken cancellationToken);
}