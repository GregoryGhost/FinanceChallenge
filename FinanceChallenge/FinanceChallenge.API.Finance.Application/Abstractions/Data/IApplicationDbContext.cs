namespace FinanceChallenge.API.Finance.Application.Abstractions.Data;

using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.Application.Core.Abstractions;

using Microsoft.EntityFrameworkCore;

public interface IApplicationDbContext: IDbContext
{
    DbSet<Currency> Currencies { get; set; }
    
    DbSet<FavoriteUserCurrency> FavoriteUserCurrencies { get; set; }
}