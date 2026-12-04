namespace Lab9Models;

public class Bird : Animal
{
    public double FlightFactor { get; }

    public Bird(string name, double weightKg, double flightFactor)
        : base(name, weightKg)
    {
        FlightFactor = flightFactor;
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()}, flight factor: {FlightFactor:F2}";
    }

    public override double CalculateMetric()
    {
        return WeightKg * 35 * FlightFactor;
    }
}
