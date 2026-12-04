class FoodPortion
{
    public string ProductName;
    public double CaloriesPer100Grams;
    public double WeightGrams;

    public FoodPortion(string productName, double caloriesPer100Grams, double weightGrams)
    {
        this.ProductName = productName;
        this.CaloriesPer100Grams = caloriesPer100Grams;
        this.WeightGrams = weightGrams;
    }

    //9. Додаткове завдання Варіант А. Другий конструктор
    public FoodPortion(string productName)
        : this(productName, 0, 100)
    {
    }

    public double CalculateCalories()
    {
        return this.CaloriesPer100Grams * this.WeightGrams / 100;
    }

    public void ChangeWeight(double newWeightGrams)
    {
        if (newWeightGrams > 0)
        {
            this.WeightGrams = newWeightGrams;
        }
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Product: {this.ProductName}");
        Console.WriteLine($"Calories per 100 g: {this.CaloriesPer100Grams:F2} kcal");
        Console.WriteLine($"Weight: {this.WeightGrams:F2} g");
    }
}
