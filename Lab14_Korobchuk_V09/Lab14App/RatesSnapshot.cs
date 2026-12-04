namespace Lab14App;

public class RatesSnapshot
{
    public string DataSource { get; set; } = "";
    public string SourceUrl { get; set; } = "";
    public DateTimeOffset SavedAt { get; set; }
    public List<CurrencyRate> Items { get; set; } = new List<CurrencyRate>();
}
