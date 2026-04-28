namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.AddFavoriteCurrencyForUser;

using FinanceChallenge.Tests.Core.Abstractions;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;
using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class AddFavoriteCurrencyForUserHandlerTests: BaseDbTest<AppDbContext>
{
    private readonly IAddFavoriteCurrencyForUserHandler _handler;
    
#pragma warning disable NUnit1032
    protected sealed override AppDbContext DbContext { get; init; }
#pragma warning restore NUnit1032
    

    public AddFavoriteCurrencyForUserHandlerTests()
    {
        DbContext = new AppDbContext(Options);
        _handler = new AddFavoriteCurrencyForUserHandler(DbContext);
    }

    [Test]
    public async Task TestAddCurrenciesToUserShouldBeSuccess()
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
        await DbContext.SaveChangesAsync();

        var command = new AddFavoriteCurrencyForUserCommand
        {
            UserId = userId,
            CurrencyIds = currencies.Select(c => c.ExternalId).ToArray()
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.FavoriteUserCurrencies.ToListAsync();
        var expected = new List<FavoriteUserCurrency>
        {
            new FavoriteUserCurrency
            {
                CurrencyId = 2,
                UserId = userId,
            },
            new FavoriteUserCurrency
            {
                CurrencyId = 1,
                UserId = userId,
            },
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }
    
    [Test]
    public async Task TestAddCurrenciesToUserShouldNotAddNonExistingCurrency()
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
        await DbContext.SaveChangesAsync();

        var command = new AddFavoriteCurrencyForUserCommand
        {
            UserId = userId,
            CurrencyIds = [Ulid.NewUlid(), Ulid.NewUlid() ]
        };

        //Act
        var result = await _handler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await DbContext.FavoriteUserCurrencies.ToArrayAsync();
        var expected = Array.Empty<FavoriteUserCurrency>();

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }
}