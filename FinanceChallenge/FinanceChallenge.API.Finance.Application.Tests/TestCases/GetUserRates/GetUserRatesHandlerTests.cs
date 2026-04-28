namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.GetUserRates;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.API.Finance.Application.Currencies.GetUserRates;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;

using FluentAssertions;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class GetUserRatesHandlerTests: BaseDbTest<AppDbContext>
{
    private readonly IGetUserRatesQueryHandler _handler;
    
#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032

    public GetUserRatesHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _handler = new GetUserRatesQueryHandler(DbContext);
    }

    [Test]
    public async Task TestGetOneSettedUserRatesShouldBeSuccess()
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

        var query = new GetUserRatesQuery
        {
            UserId = userId
        };

        //Act
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        var actual = result.Value;
        var expected = new GetUserRatesResponse
        {
            Rates =
            [
                new CurrencyDto
                {
                    Id = currencies[0].ExternalId.ToString(),
                    Name = "USD",
                    Rate = 80
                }
            ]
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }

    [Test]
    public async Task TestGetSomeSettedUserRatesShouldBeSuccess()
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
            new Currency
            {
                ExternalId = Ulid.NewUlid(),
                Name = "EURO2",
                ProviderId = "TestId3",
                Rate = 150
            },
        };

        await DbContext.Currencies.AddRangeAsync(currencies);

        var userCurrencies = new[]
        {
            new FavoriteUserCurrency
            {
                CurrencyId = 1,
                UserId = userId
            },
            new FavoriteUserCurrency
            {
                CurrencyId = 3,
                UserId = userId
            }
        };
        await DbContext.FavoriteUserCurrencies.AddRangeAsync(userCurrencies);
        await DbContext.SaveChangesAsync();

        var query = new GetUserRatesQuery
        {
            UserId = userId
        };

        //Act
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        var actual = result.Value;
        var expected = new GetUserRatesResponse
        {
            Rates =
            [
                new CurrencyDto
                {
                    Id = currencies[0].ExternalId.ToString(),
                    Name = "USD",
                    Rate = 80
                },
                new CurrencyDto
                {
                    Id = currencies[2].ExternalId.ToString(),
                    Name = "EURO2",
                    Rate = 150
                }
            ]
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }

    [Test]
    public async Task TestGetUnsettedUserRatesShouldBeSuccess()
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
            new Currency
            {
                ExternalId = Ulid.NewUlid(),
                Name = "EURO2",
                ProviderId = "TestId3",
                Rate = 150
            },
        };

        await DbContext.Currencies.AddRangeAsync(currencies);

        var query = new GetUserRatesQuery
        {
            UserId = userId
        };

        //Act
        var result = await _handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        var actual = result.Value;
        var expected = new GetUserRatesResponse
        {
            Rates = Array.Empty<CurrencyDto>(),
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }
}