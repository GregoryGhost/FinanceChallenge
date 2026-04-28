namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.RemoveUserCurrencies;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Finance.Application.Currencies.RemoveUserCurrencies;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class RemoveUserCurrenciesHandlerTests: BaseDbTest<AppDbContext>
{
    private readonly IRemoveUserCurrenciesCommandHandler _handler;
    
#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    public RemoveUserCurrenciesHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _handler = new RemoveUserCurrenciesCommandHandler(DbContext);
    }

    [Test]
    public async Task RemoveUserCurrenciesShouldSuccess()
    {
        //Arrange
        var userId = Ulid.NewUlid();
        var currencies = new List<Currency>
        {
            new Currency
            {
                ExternalId = Ulid.NewUlid(),
                Name = "USD",
                ProviderId = "TestId1",
                Rate = 80
            },
            new Currency
            {
                ExternalId = Ulid.NewUlid(),
                Name = "EURO",
                ProviderId = "TestId2",
                Rate = 100
            },
        };

        await DbContext.Currencies.AddRangeAsync(currencies);

        var userCurrencies = new[]
        {
            new FavoriteUserCurrency
            {
                CurrencyId = 1,
                UserId = userId
            }
        };
        await DbContext.FavoriteUserCurrencies.AddRangeAsync(userCurrencies);
        await DbContext.SaveChangesAsync();
        
        //Act
        var query = new RemoveUserCurrenciesCommand
        {
            UserCurrencyIds =
            [
                currencies[0].ExternalId
            ],
            UserId = userId
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actualUserCurrencies = await DbContext.FavoriteUserCurrencies
                                   .Where(uc => uc.UserId == userId).ToListAsync();
        
        actualUserCurrencies.Should().BeEmpty();
    }
    
    [Test]
    public async Task RemoveUnknownUserCurrenciesShouldSuccess()
    {
        //Arrange
        var userId = Ulid.NewUlid();
        var currencies = new List<Currency>
        {
            new Currency
            {
                ExternalId = Ulid.NewUlid(),
                Name = "USD",
                ProviderId = "TestId1",
                Rate = 80
            },
            new Currency
            {
                ExternalId = Ulid.NewUlid(),
                Name = "EURO",
                ProviderId = "TestId2",
                Rate = 100
            },
        };

        await DbContext.Currencies.AddRangeAsync(currencies);

        var userCurrencies = new[]
        {
            new FavoriteUserCurrency
            {
                CurrencyId = 1,
                UserId = userId
            }
        };
        await DbContext.FavoriteUserCurrencies.AddRangeAsync(userCurrencies);
        await DbContext.SaveChangesAsync();
        
        //Act
        var query = new RemoveUserCurrenciesCommand
        {
            UserCurrencyIds =
            [
                currencies[1].ExternalId
            ],
            UserId = userId
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actualUserCurrencies = await DbContext.FavoriteUserCurrencies
                                                  .Where(uc => uc.UserId == userId).ToListAsync();
        
        actualUserCurrencies.Should().Equal(userCurrencies);
    }
}