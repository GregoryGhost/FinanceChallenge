namespace FinanceChallenge.API.Finance.Infrastructure.Services.BankService;

using System.Xml.Serialization;

using FinanceChallenge.API.Finance.Application.Abstractions.Data.BankService;

internal sealed class BankService: IBankService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private const string GET_EXCHANGE_RATES_URL = "scripts/XML_daily.asp";

    public BankService(HttpClient httpClient, BankServiceOptions options)
    {
        _httpClient = httpClient;
        _baseUrl = options.BaseUrl.TrimEnd('/');
    }

    /// <inheritdoc />
    public async Task<IValCurs> GetExchangeRatesAsync(CancellationToken cancellationToken)
    {
        var url = $"{_baseUrl}/{GET_EXCHANGE_RATES_URL}";
        var xmlCurrenciesResponse = await _httpClient.GetAsync(url, cancellationToken);
        xmlCurrenciesResponse.EnsureSuccessStatusCode();
        var stream = await xmlCurrenciesResponse.Content.ReadAsStreamAsync(cancellationToken);

        var serializer = new XmlSerializer(typeof(ValCurs));
        var valCurs = (IValCurs) serializer.Deserialize(stream)!;
        
        return valCurs;
    }
}