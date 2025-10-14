namespace FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Data;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

using Microsoft.EntityFrameworkCore;

public interface ISyncCurrenciesCommandHandler : ICommandHandler<SyncCurrenciesCommand>;

internal class SyncCurrenciesCommandHandler: ISyncCurrenciesCommandHandler
{
    private readonly IApplicationDbContext _dbContext;

    public SyncCurrenciesCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UnitResult<IError<DomainError>>> HandleAsync(SyncCurrenciesCommand command, CancellationToken cancellationToken)
    {
        var dtos = command.Currencies;
        var existingCurrencies = await _dbContext.Currencies
                                                 .Where(c => dtos.Select(d => d.Id).Contains(c.ProviderId))
                                                 .ToDictionaryAsync(c => c.ProviderId, StringComparer.OrdinalIgnoreCase, cancellationToken: cancellationToken);

        var toAdd = new List<Currency>();

        foreach (var dto in dtos)
        {
            if (existingCurrencies.TryGetValue(dto.Id, out var existing))
            {
                existing.Rate = dto.Rate;
                existing.Name = dto.Name;
            }
            else
            {
                toAdd.Add(new Currency
                {
                    ExternalId = Ulid.NewUlid(),
                    ProviderId = dto.Id,
                    Name = dto.Name,
                    Rate = dto.Rate
                });
            }
        }

        if (toAdd.Count != 0)
        {
            _dbContext.Currencies.AddRange(toAdd);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return UnitResult.Success<IError<DomainError>>();
    }
}