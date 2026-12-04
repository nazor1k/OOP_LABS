namespace Lab10Models;

public class ComputerEntry : IEntry
{
    public string Code { get; }
    public string Manufacturer { get; }
    public string OperatingSystem { get; }
    public int RamGb { get; }

    public ComputerEntry(string code, string manufacturer, string operatingSystem, int ramGb)
    {
        Code = code;
        Manufacturer = manufacturer;
        OperatingSystem = operatingSystem;
        RamGb = ramGb;
    }

    public string GetInfo()
    {
        return $"{Code}: manufacturer - {Manufacturer}, OS - {OperatingSystem}, RAM - {RamGb} GB";
    }
}
