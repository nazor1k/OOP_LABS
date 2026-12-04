namespace Lab11Models;

public class StatusReporter
{
    public string UnitName { get; }

    public StatusReporter(string unitName)
    {
        UnitName = unitName;
    }

    public void PrintShort(int value)
    {
        Console.WriteLine($"Short: resolved {value} {UnitName}");
    }

    public void PrintDetailed(int value)
    {
        Console.WriteLine($"Detailed: threshold of resolved {UnitName} reached, value - {value}");
    }
}
