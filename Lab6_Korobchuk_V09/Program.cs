using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //5.3. Обов’язкова робота з об’єктами в Main
        Console.WriteLine("Lab work №6 Класи об’єкти та конструктори в C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        Console.WriteLine("Variant: 9");
        Console.WriteLine("Class type: I. FoodPortion");

        FoodPortion firstObject = new FoodPortion("Йогурт", 62, 250);
        FoodPortion secondObject = new FoodPortion("Хліб", 240, 80);

        Console.WriteLine("\nFirst object:");
        firstObject.PrintInfo();
        Console.WriteLine($"Calories: {firstObject.CalculateCalories():F2} kcal");

        Console.WriteLine("\nSecond object:");
        secondObject.PrintInfo();
        Console.WriteLine($"Calories: {secondObject.CalculateCalories():F2} kcal");

        Console.WriteLine("\nChange weight of the first object to 300 g.");
        firstObject.ChangeWeight(300);

        Console.WriteLine("\nFirst object after change:");
        firstObject.PrintInfo();
        Console.WriteLine($"Calories: {firstObject.CalculateCalories():F2} kcal");

        Console.WriteLine("\nSecond object was not changed:");
        secondObject.PrintInfo();
        Console.WriteLine($"Calories: {secondObject.CalculateCalories():F2} kcal");

        //5.4. Перевірка неправильного значення
        Console.WriteLine("\nTry to change weight of the first object to -50 g.");
        firstObject.ChangeWeight(-50);
        firstObject.PrintInfo();

        Console.WriteLine("\nTry to change weight of the first object to 0 g.");
        firstObject.ChangeWeight(0);
        firstObject.PrintInfo();

        Console.WriteLine("\nTwo variables refer to one object:");
        FoodPortion sameObject = firstObject;
        sameObject.ChangeWeight(200);

        Console.WriteLine("\nOutput through firstObject:");
        firstObject.PrintInfo();
        Console.WriteLine($"Calories: {firstObject.CalculateCalories():F2} kcal");

        Console.WriteLine("\nOutput through sameObject:");
        sameObject.PrintInfo();
        Console.WriteLine($"Calories: {sameObject.CalculateCalories():F2} kcal");

        //9. Додаткове завдання Варіант А. Другий конструктор
        FoodPortion fullObject = new FoodPortion("Банан", 89, 120);
        FoodPortion shortObject = new FoodPortion("Вода");

        Console.WriteLine("\nObject created with main constructor:");
        fullObject.PrintInfo();
        Console.WriteLine($"Calories: {fullObject.CalculateCalories():F2} kcal");

        Console.WriteLine("\nObject created with second constructor:");
        shortObject.PrintInfo();
        Console.WriteLine($"Calories: {shortObject.CalculateCalories():F2} kcal");
    }
}
