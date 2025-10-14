namespace FinanceChallenge.API.Finance.Application.Currencies.GetDailyCurrencies;

using System.Diagnostics;
using System.Globalization;
using System.Xml.Serialization;

using CSharpFunctionalExtensions;

using FinanceChallenge.API.Finance.Application.Abstractions.Dtos;
using FinanceChallenge.Application.Core.Abstractions.ErrorHandling;
using FinanceChallenge.Application.Core.Abstractions.Messaging;

public interface IGetDailyCurrenciesQueryHandler : IQueryHandler<GetDailyCurrenciesQuery, GetDailyCurrenciesResponse>;

internal class GetDailyCurrenciesQueryHandler : IGetDailyCurrenciesQueryHandler
{
    private readonly HttpClient _httpClient;

    public GetDailyCurrenciesQueryHandler(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<GetDailyCurrenciesResponse, IError<DomainError>>> HandleAsync(GetDailyCurrenciesQuery query,
        CancellationToken cancellationToken)
    {
        const string Url = "https://www.cbr.ru/scripts/XML_daily.asp";
        var xmlCurrenciesResponse = await _httpClient.GetAsync(Url, cancellationToken);
        xmlCurrenciesResponse.EnsureSuccessStatusCode();
        var stream = await xmlCurrenciesResponse.Content.ReadAsStreamAsync(cancellationToken);

        var serializer = new XmlSerializer(typeof(ValCurs));
        var valCurs = (ValCurs) serializer.Deserialize(stream)!;

        var dtos = valCurs.Valutes.Where(
                              x => !string.IsNullOrEmpty(x.Id) && !string.IsNullOrEmpty(x.Name) &&
                                   !string.IsNullOrEmpty(x.VunitRate))
                          .Select(
                              v =>
                              {
                                  Debug.Assert(v.VunitRate != null, "v.VunitRate != null");
                                  var rate = decimal.Parse(v.VunitRate.Replace(',', '.'), CultureInfo.InvariantCulture);
                                  Debug.Assert(v.Name != null, "v.Name != null");
                                  Debug.Assert(v.Id != null, "v.Id != null");
                                  return new CurrencyDto(v.Id, v.Name, rate);
                              })
                          .ToArray();

        var response = new GetDailyCurrenciesResponse
        {
            Currencies = dtos
        };

        return response;
    }
}