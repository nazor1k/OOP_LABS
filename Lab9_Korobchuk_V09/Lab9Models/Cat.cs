namespace Lab9Models;

//10. Додаткове завдання Варіант А. Третій конкретний клас
public class Cat : Animal
{
    public int MealsPerDay { get; }

    public Cat(string name, double weightKg, int mealsPerDay)
        : base(name, weightKg)
    {
        MealsPerDay = mealsPerDay;
    }

    public override string GetDescription()
    {
        return $"{base.GetDescription()}, meals per day: {MealsPerDay}";
    }

    public override double CalculateMetric()
    {
        return WeightKg * 10 * MealsPerDay;
    }
}
