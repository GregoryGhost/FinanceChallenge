namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.GetCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.API.Finance.Application.Currencies.GetCurrencies;
using FinanceChallenge.API.Finance.Domain.Currencies;
using FinanceChallenge.API.Finance.Infrastructure.Database;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;

public class GetCurrenciesHandlerTests
{
    private readonly AppDbContext _dbContext;

    private readonly GetCurrenciesQueryHandler _getCurrenciesQueryHandler;

    public GetCurrenciesHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
                      .UseInMemoryDatabase("Test")
                      .Options;
        _dbContext = new AppDbContext(options);
        _getCurrenciesQueryHandler = new GetCurrenciesQueryHandler(_dbContext);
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
    public async Task TestGetCurrenciesShouldBeSuccess()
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

        await _dbContext.Currencies.AddRangeAsync(currencies);
        await _dbContext.SaveChangesAsync();

        var query = new GetCurrenciesQuery();

        //Act
        var result = await _getCurrenciesQueryHandler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        var actual = result.Value;
        var expected = new GetCurrenciesResponse
        {
            Currencies = new List<CurrencyDto>
            {
                new CurrencyDto
                {
                    Id = currencies[0].ExternalId.ToString(),
                    Name = "USD",
                    Rate = 80
                },
                new CurrencyDto
                {
                    Id = currencies[1].ExternalId.ToString(),
                    Name = "EURO",
                    Rate = 100
                }
            }
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }
}