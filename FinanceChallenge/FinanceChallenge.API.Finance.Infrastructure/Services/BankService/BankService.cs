namespace FinanceChallenge.API.Finance.Infrastructure.Services.BankService;

using System.Xml.Serialization;

using FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;

internal sealed class BankService: IBankService
{
    private readonly HttpClient _httpClient;
    private const string BASE_URL = "https://www.cbr.ru";
    private const string GET_EXCHANGE_RATES_URL = $"{BASE_URL}/scripts/XML_daily.asp";

    public BankService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IValCurs> GetExchangeRatesAsync(CancellationToken cancellationToken)
    {
        var xmlCurrenciesResponse = await _httpClient.GetAsync(GET_EXCHANGE_RATES_URL, cancellationToken);
        xmlCurrenciesResponse.EnsureSuccessStatusCode();
        var stream = await xmlCurrenciesResponse.Content.ReadAsStreamAsync(cancellationToken);

        var serializer = new XmlSerializer(typeof(ValCurs));
        var valCurs = (IValCurs) serializer.Deserialize(stream)!;
        
        return valCurs;
    }
}