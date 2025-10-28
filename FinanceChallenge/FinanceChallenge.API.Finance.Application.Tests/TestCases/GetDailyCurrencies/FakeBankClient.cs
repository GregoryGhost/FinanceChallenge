namespace FinanceChallenge.API.Finance.Application.Tests.TestCases.GetDailyCurrencies;

using RichardSzalay.MockHttp;

internal sealed class FakeBankClient
{
    private readonly MockHttpMessageHandler _handler;
    private const string BASE_URL = "https://www.cbr.ru";
    private const string GET_EXCHANGE_RATES_URL = $"{BASE_URL}/scripts/XML_daily.asp";
    public FakeBankClient(string getDailyCurrenciesRawXmlData)
    {
        _handler = new MockHttpMessageHandler();
        
        _handler.When(GET_EXCHANGE_RATES_URL).Respond("application/xml", getDailyCurrenciesRawXmlData);
    }
    public HttpClient ToHttpClient()
    {
        return _handler.ToHttpClient();
    }
}