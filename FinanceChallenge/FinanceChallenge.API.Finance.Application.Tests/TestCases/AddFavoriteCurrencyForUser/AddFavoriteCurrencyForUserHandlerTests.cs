namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.AddFavoriteCurrencyForUser;

using FinanceChallenge.API.Finance.Application.Currencies.AddFavoriteCurrencyForUser;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;

public class AddFavoriteCurrencyForUserHandlerTests
{
    private readonly IAddFavoriteCurrencyForUserHandler _addFavoriteCurrencyHandler;

    private readonly AppDbContext _dbContext;

    public AddFavoriteCurrencyForUserHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
                      .UseInMemoryDatabase("Test")
                      .Options;
        _dbContext = new AppDbContext(options);
        _addFavoriteCurrencyHandler = new AddFavoriteCurrencyForUserHandler(_dbContext);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _dbContext?.Dispose();
    }

    [SetUp]
    public void Setup()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.ChangeTracker.Clear();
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

        await _dbContext.Currencies.AddRangeAsync(currencies);
        await _dbContext.SaveChangesAsync();

        var command = new AddFavoriteCurrencyForUserCommand
        {
            UserId = userId,
            CurrencyIds = currencies.Select(c => c.ExternalId).ToArray()
        };

        //Act
        var result = await _addFavoriteCurrencyHandler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await _dbContext.FavoriteUserCurrencies.ToListAsync();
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

        await _dbContext.Currencies.AddRangeAsync(currencies);
        await _dbContext.SaveChangesAsync();

        var command = new AddFavoriteCurrencyForUserCommand
        {
            UserId = userId,
            CurrencyIds = [Ulid.NewUlid(), Ulid.NewUlid() ]
        };

        //Act
        var result = await _addFavoriteCurrencyHandler.HandleAsync(command, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);

        var actual = await _dbContext.FavoriteUserCurrencies.ToArrayAsync();
        var expected = Array.Empty<FavoriteUserCurrency>();

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }
}