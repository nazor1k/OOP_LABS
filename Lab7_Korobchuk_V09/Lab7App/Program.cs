using System.Text;
using Lab7Library.Calculations;
using Lab7Library.TextProcessing;

namespace Lab7App;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //6.1. Загальне завдання
        Console.WriteLine("Lab work №7 Простори імен та бібліотека класів у C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        Console.WriteLine("Variant: 9");
        Console.WriteLine("Math operation: I. Discounted cost");
        Console.WriteLine("Text operation: S. Count uppercase letters");

        //6.2. Математичні операції. Тип I. Вартість зі знижкою
        Console.WriteLine("\nTest 1:");
        PrintDiscountedCost(250, 4, 10);

        Console.WriteLine("\nTest 2:");
        PrintDiscountedCost(99.99, 3, 0);

        Console.WriteLine("\nTest 3 (wrong discount):");
        PrintDiscountedCost(100, 2, 150);

        Console.WriteLine("\nTest 4 (wrong quantity):");
        PrintDiscountedCost(100, 0, 20);

        //6.3. Текстові операції. Тип S. Кількість великих літер
        string firstText = "Луцький НТУ, група ІПЗ-21";

        int firstCount = Lab7Library.TextProcessing.TextTools.CountUppercaseLetters(firstText);

        Console.WriteLine($"\nText: >{firstText}<");
        Console.WriteLine($"Uppercase letters: {firstCount}");

        string secondText = "hello world 2026";
        int secondCount = TextTools.CountUppercaseLetters(secondText);

        Console.WriteLine($"\nText: >{secondText}<");
        Console.WriteLine($"Uppercase letters: {secondCount}");

        string emptyText = "";
        int emptyCount = TextTools.CountUppercaseLetters(emptyText);

        Console.WriteLine($"\nText: >{emptyText}<");
        Console.WriteLine($"Uppercase letters: {emptyCount}");

        //9. Додаткове завдання Варіант А. Внутрішній допоміжний клас
        // bool isPositive = Lab7Library.Common.ValidationTools.IsPositive(5);
        // Помилка компілятора CS0122: 'ValidationTools' is inaccessible due to its protection level
    }

    static void PrintDiscountedCost(double price, int quantity, double discountPercent)
    {
        double cost = MathTools.CalculateDiscountedCost(price, quantity, discountPercent);

        Console.WriteLine($"Price: {price:F2}, quantity: {quantity}, discount: {discountPercent:F2}%");

        if (double.IsNaN(cost))
        {
            Console.WriteLine("Wrong data. Price and quantity must be positive, discount from 0 to 100.");
        }
        else
        {
            Console.WriteLine($"Discounted cost: {cost:F2}");
        }
    }
}
