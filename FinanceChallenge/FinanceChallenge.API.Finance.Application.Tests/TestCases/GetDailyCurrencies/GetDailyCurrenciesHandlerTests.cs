namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.GetDailyCurrencies;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;
using FinanceChallenge.API.Finance.Infrastructure.Services.BankService;

using FluentAssertions;

using FinanceChallenge.Tests.Core.Settings;

[TestFixture]
[FluentAssertionLicenseWarningTurnOff]
public class GetDailyCurrenciesHandlerTests
{
    [Test]
    public async Task TestDeserializationOfDailyCurrenciesShouldBeSuccess()
    {
        //Arrange
        const string RawXmlDailyCurrenciesData = """
                                                 <ValCurs Date="28.10.2025"
                                                          name="Foreign Currency Market">
                                                     <Valute ID="R01010">
                                                         <NumCode>036</NumCode>
                                                         <CharCode>AUD</CharCode>
                                                         <Nominal>1</Nominal>
                                                         <Name>Австралийский доллар</Name>
                                                         <Value>51,6008</Value>
                                                         <VunitRate>51,6008</VunitRate>
                                                     </Valute>
                                                     <Valute ID="R01020A">
                                                         <NumCode>944</NumCode>
                                                         <CharCode>AZN</CharCode>
                                                         <Nominal>1</Nominal>
                                                         <Name>Азербайджанский манат</Name>
                                                         <Value>46,4616</Value>
                                                         <VunitRate>46,4616</VunitRate>
                                                     </Valute>
                                                 </ValCurs>
                                                 """;
        var fakeHttpClient = new FakeBankClient(RawXmlDailyCurrenciesData).ToHttpClient();
        var options = new BankServiceOptions { BaseUrl = "https://www.cbr.ru" };
        var bankService = new BankService(fakeHttpClient, options);
        var handler = new GetDailyCurrenciesQueryHandler(bankService);
        var query = new GetDailyCurrenciesQuery();

        //Act
        var result = await handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        var actual = result.Value;
        var expected = new GetDailyCurrenciesResponse
        {
            Currencies = new List<CurrencyDto>
            {
                new CurrencyDto
                {
                    Id = "R01010",
                    Name = "Австралийский доллар",
                    Rate = 51.6008m
                },
                new CurrencyDto
                {
                    Id = "R01020A",
                    Name = "Азербайджанский манат",
                    Rate = 46.4616m
                }
            }
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }

    [Test]
    public async Task TestGetDailyCurrenciesShouldBeSuccess()
    {
        //Arrange
        var initialRates = new ValCurs
        {
            Valutes =
            [
                new Valute
                {
                    Id = "R01010",
                    NumCode = "036",
                    CharCode = "AUD",
                    Nominal = 1,
                    Name = "Австралийский доллар",
                    Value = "51,6008",
                    VunitRate = "51,6008"
                },
                new Valute
                {
                    Id = "R01020A",
                    NumCode = "944",
                    CharCode = "AZN",
                    Nominal = 1,
                    Name = "Азербайджанский манат",
                    Value = "46,4616",
                    VunitRate = "46,4616"
                }
            ]
        };
        var fakeBankService = new FakeBankService(initialRates);
        var handler = new GetDailyCurrenciesQueryHandler(fakeBankService);
        var query = new GetDailyCurrenciesQuery();

        //Act
        var result = await handler.HandleAsync(query, CancellationToken.None);

        //Assert
        Assert.That(result.IsSuccess, Is.True);
        var actual = result.Value;
        var expected = new GetDailyCurrenciesResponse
        {
            Currencies = new List<CurrencyDto>
            {
                new CurrencyDto
                {
                    Id = "R01010",
                    Name = "Австралийский доллар",
                    Rate = 51.6008m
                },
                new CurrencyDto
                {
                    Id = "R01020A",
                    Name = "Азербайджанский манат",
                    Rate = 46.4616m
                }
            }
        };

        actual.Should().BeOfType(expected.GetType());
        actual.Should().BeEquivalentTo(expected);
    }
}