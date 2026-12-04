namespace Lab9Models;

public abstract class Animal : ICalculable
{
    public string Name { get; }
    public double WeightKg { get; }

    protected Animal(string name, double weightKg)
    {
        Name = name;
        WeightKg = weightKg;
    }

    public virtual string GetDescription()
    {
        return $"Name: {Name}, weight: {WeightKg:F2} kg";
    }

    public abstract double CalculateMetric();
}
