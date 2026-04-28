namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.SyncCurrencies;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.API.Finance.Application.Currencies.SyncCurrencies;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class SyncCurrenciesHandlerTests : BaseDbTest<AppDbContext>
{
    private readonly ISyncCurrenciesCommandHandler _handler;

    public SyncCurrenciesHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _handler = new SyncCurrenciesCommandHandler(DbContext);
    }

#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    [Test]
    public async Task AddNewCurrenciesOnNonExistingCurrenciesShouldSuccess()
    {
        //Arrange
        //There is no currencies data in the database.

        //Act
        var query = new SyncCurrenciesCommand
        {
            Currencies =
            [
                new CurrencyDto
                {
                    Id = "TestId1",
                    Name = "USD",
                    Rate = 100
                },
                new CurrencyDto
                {
                    Id = "TestId2",
                    Name = "EURO",
                    Rate = 120
                }
            ],
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.Currencies.ToArrayAsync();
        var expected = new[]
        {
            new Currency
            {
                ProviderId = "TestId1",
                Name = "USD",
                Rate = 100
            },
            new Currency
            {
                ProviderId = "TestId2",
                Name = "EURO",
                Rate = 120
            },
        };

        actual.Should().BeEquivalentTo(expected, options => options.Including(c => c.ProviderId).Including(c => c.Rate));
    }

    [Test]
    public async Task SyncExistingCurrenciesShouldSuccess()
    {
        //Arrange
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
        await DbContext.SaveChangesAsync();

        //Act
        var query = new SyncCurrenciesCommand
        {
            Currencies =
            [
                new CurrencyDto
                {
                    Id = "TestId1",
                    Name = "USD",
                    Rate = 100
                },
                new CurrencyDto
                {
                    Id = "TestId2",
                    Name = "EURO",
                    Rate = 120
                }
            ],
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.Currencies.ToArrayAsync();
        var expected = new[]
        {
            new Currency
            {
                ProviderId = "TestId1",
                Name = "USD",
                Rate = 100
            },
            new Currency
            {
                ProviderId = "TestId2",
                Name = "EURO",
                Rate = 120
            },
        };

        actual.Should().BeEquivalentTo(expected, options => options.Including(c => c.ProviderId).Including(c => c.Rate));
    }
    
    [Test]
    public async Task AddNewCurrenciesOnSyncExistingCurrenciesShouldSuccess()
    {
        //Arrange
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
        await DbContext.SaveChangesAsync();

        //Act
        var query = new SyncCurrenciesCommand
        {
            Currencies =
            [
                new CurrencyDto
                {
                    Id = "TestId3",
                    Name = "USD2",
                    Rate = 100
                },
            ],
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.Currencies.ToArrayAsync();
        var expected = new[]
        {
            new Currency
            {
                ProviderId = "TestId1",
                Name = "USD",
                Rate = 80
            },
            new Currency
            {
                ProviderId = "TestId2",
                Name = "EURO",
                Rate = 100
            },
            new Currency
            {
                ProviderId = "TestId3",
                Name = "USD2",
                Rate = 100
            },
        };

        actual.Should().BeEquivalentTo(expected, options => options.Including(c => c.ProviderId).Including(c => c.Rate));
    }
    
    [Test]
    public async Task TargetedCurrenciesAreUpdatedOnSyncExistingCurrenciesShouldSuccess()
    {
        //Arrange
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
        await DbContext.SaveChangesAsync();

        //Act
        var query = new SyncCurrenciesCommand
        {
            Currencies =
            [
                new CurrencyDto
                {
                    Id = "TestId2",
                    Name = "EURO",
                    Rate = 300
                },
            ],
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.Currencies.ToArrayAsync();
        var expected = new[]
        {
            new Currency
            {
                ProviderId = "TestId1",
                Name = "USD",
                Rate = 80
            },
            new Currency
            {
                ProviderId = "TestId2",
                Name = "EURO",
                Rate = 300
            },
        };

        actual.Should().BeEquivalentTo(expected, options => options.Including(c => c.ProviderId).Including(c => c.Rate));
    }
    
    [Test]
    public async Task SyncNameOfCurrenciesShouldSuccess()
    {
        //Arrange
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
        await DbContext.SaveChangesAsync();

        //Act
        var query = new SyncCurrenciesCommand
        {
            Currencies =
            [
                new CurrencyDto
                {
                    Id = "TestId2",
                    Name = "EURO_TEST",
                    Rate = 100
                },
            ],
        };
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.Currencies.ToArrayAsync();
        var expected = new[]
        {
            new Currency
            {
                ProviderId = "TestId1",
                Name = "USD",
            },
            new Currency
            {
                ProviderId = "TestId2",
                Name = "EURO_TEST",
            },
        };

        actual.Should().BeEquivalentTo(expected, options => options.Including(c => c.ProviderId).Including(c => c.Name));
    }
}