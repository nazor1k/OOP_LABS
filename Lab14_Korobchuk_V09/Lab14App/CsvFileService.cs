using System.Globalization;
using System.IO;
using System.Text;

namespace Lab14App;

//10. Завдання для вищої оцінки. Варіант А. Підтримка двох форматів
public static class CsvFileService
{
    public static async Task ExportAsync(string filePath, List<CurrencyRate> rates)
    {
        StringBuilder csv = new StringBuilder();

        csv.AppendLine("Code,Name,Rate (UAH),Exchange date");

        foreach (CurrencyRate rate in rates)
        {
            string rateText = rate.Rate.ToString(CultureInfo.InvariantCulture);

            csv.AppendLine($"{Escape(rate.Code)},{Escape(rate.Name)},{rateText},{Escape(rate.ExchangeDate)}");
        }

        await File.WriteAllTextAsync(filePath, csv.ToString(), new UTF8Encoding(true));
    }

    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }
}
