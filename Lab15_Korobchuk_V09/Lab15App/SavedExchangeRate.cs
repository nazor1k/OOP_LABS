namespace Lab15App;

public class SavedExchangeRate
{
    public int Id { get; set; }

    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public double Rate { get; set; }
    public string ExchangeDate { get; set; } = "";

    public string SourceUrl { get; set; } = "";
    public DateTime SavedAtUtc { get; set; }

    public string Notes { get; set; } = "";
    public bool IsFavorite { get; set; }
}
