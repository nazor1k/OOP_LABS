using System.Net.Http;
using System.Text.Json;

namespace Lab13App;

public static class CurrencyService
{
    private static readonly HttpClient Client = new HttpClient();

    private const string Url = "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchangenew?json";

    public static async Task<List<CurrencyRate>> LoadRatesAsync()
    {
        string json = await Client.GetStringAsync(Url);

        return ParseRates(json);
    }

    public static List<CurrencyRate> ParseRates(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json);

        List<CurrencyRate> rates = new List<CurrencyRate>();

        foreach (JsonElement item in document.RootElement.EnumerateArray())
        {
            CurrencyRate rate = new CurrencyRate
            {
                Code = item.GetProperty("cc").GetString() ?? "",
                Name = item.GetProperty("txt").GetString() ?? "",
                Rate = item.GetProperty("rate").GetDouble(),
                ExchangeDate = item.GetProperty("exchangedate").GetString() ?? ""
            };

            rates.Add(rate);
        }

        return rates;
    }
}
