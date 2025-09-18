namespace FinanceChallenge.API.Finance;

using System.Globalization;
using System.Xml.Serialization;

using FinanceChallenge.API.Finance.DTOs;
using FinanceChallenge.API.Finance.Domain;
using FinanceChallenge.API.Finance.Domain.Currencies;

using TickerQ.Utilities.Base;

public class CurrencySyncJob
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _dbContext;

    public CurrencySyncJob(HttpClient httpClient, AppDbContext dbContext)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
    }

    /// <summary>
    /// Run a synchronization CRON task for getting some relevant currencies every hour.
    /// </summary>
    [TickerFunction("CurrencySyncJob", cronExpression: "0 * * * *")]
    public async Task RunSynchronizationAsync()
    {
        var dtos = await GetCurrenciesAsync();
        await SyncCurrenciesAsync(dtos);
    }

    private async Task<IReadOnlyCollection<CurrencyDto>> GetCurrenciesAsync()
    {
        const string Url = "https://www.cbr.ru/scripts/XML_daily.asp";
        var response = await _httpClient.GetAsync(Url);
        response.EnsureSuccessStatusCode();
        var stream = await response.Content.ReadAsStreamAsync();

        var serializer = new XmlSerializer(typeof(ValCurs));
        var valCurs = (ValCurs)serializer.Deserialize(stream)!;

        var dtos = valCurs.Valutes.Select(v =>
        {
            var rate = decimal.Parse(v.VunitRate.Replace(',', '.'), CultureInfo.InvariantCulture);
            return new CurrencyDto(v.Id, v.Name, rate);
        }).ToList();

        return dtos;
    }

    private async Task SyncCurrenciesAsync(IReadOnlyCollection<CurrencyDto> dtos)
    {
        // Загружаем существующие валюты сразу по ExternalId
        var existingCurrencies = await _dbContext.Currencies
                                                .Where(c => dtos.Select(d => d.Id).Contains(c.ExternalId))
                                                .ToDictionaryAsync(c => c.ExternalId, StringComparer.OrdinalIgnoreCase);

        var toAdd = new List<Currency>();

        foreach (var dto in dtos)
        {
            if (existingCurrencies.TryGetValue(dto.Id, out var existing))
            {
                existing.Rate = dto.Rate;
                existing.Name = dto.Name; // Можно обновлять имя, если меняется
            }
            else
            {
                toAdd.Add(new Currency
                {
                    ExternalId = dto.Id,
                    Name = dto.Name,
                    Rate = dto.Rate
                });
            }
        }

        if (toAdd.Count != 0)
        {
            _dbContext.Currencies.AddRange(toAdd);
        }

        await _dbContext.SaveChangesAsync();
    }
}