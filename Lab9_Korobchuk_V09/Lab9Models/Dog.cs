namespace Lab9Models;

public class Dog : Animal
{
    public double ActivityFactor { get; }

    public Dog(string name, double weightKg, double activityFactor)
        : base(name, weightKg)
    {
        ActivityFactor = activityFactor;
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()}, activity factor: {ActivityFactor:F2}";
    }

    public override double CalculateMetric()
    {
        return WeightKg * 20 * ActivityFactor;
    }
}
