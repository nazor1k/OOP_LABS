using System.Text;
using Lab9Models;

namespace Lab9App;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //6.5. Поліморфна робота в Program.cs
        Console.WriteLine("Lab work №9 Поліморфізм, абстрактні класи й інтерфейси в C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        Console.WriteLine("Variant: 9");
        Console.WriteLine("Hierarchy type: I. Animals, P = 9");

        Console.WriteLine("\nClass hierarchy:");
        Console.WriteLine("ICalculable");
        Console.WriteLine("     ^ implements");
        Console.WriteLine("Animal [abstract]");
        Console.WriteLine("|- Dog");
        Console.WriteLine("|- Bird");
        Console.WriteLine("`- Cat");

        Dog dog = new Dog("Пес 9", 17, 1.1);

        Bird bird = new Bird("Птах 9", 1.4, 1.0);

        // Тип змінної - Animal, фактичний тип об'єктів - Dog і Bird.
        Animal[] animals =
        {
            dog,
            bird
        };

        Console.WriteLine("\nCalls through base type:");

        foreach (Animal animal in animals)
        {
            Console.WriteLine(animal.GetDescription());
            Console.WriteLine($"Daily food: {animal.CalculateMetric():F2} g");
        }

        ICalculable[] calculations =
        {
            dog,
            bird
        };

        Console.WriteLine("\nCalls through interface:");

        foreach (ICalculable item in calculations)
        {
            Console.WriteLine($"Result: {item.CalculateMetric():F2} g");
        }

        //10. Додаткове завдання Варіант А. Третій конкретний клас
        Cat cat = new Cat("Кіт 9", 4.5, 3);

        Animal[] allAnimals =
        {
            dog,
            bird,
            cat
        };

        Console.WriteLine("\nCalls through base type with third class:");

        foreach (Animal animal in allAnimals)
        {
            Console.WriteLine(animal.GetDescription());
            Console.WriteLine($"Daily food: {animal.CalculateMetric():F2} g");
        }

        ICalculable[] allCalculations =
        {
            dog,
            bird,
            cat
        };

        Console.WriteLine("\nCalls through interface with third class:");

        foreach (ICalculable item in allCalculations)
        {
            Console.WriteLine($"Result: {item.CalculateMetric():F2} g");
        }
    }
}
