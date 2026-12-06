using System.Text;

namespace Lab12App;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("Lab work №12 LINQ: запити до колекцій у C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        int variant = 9;
        Console.WriteLine($"Variant: {variant}");
        Console.WriteLine("Data type: I. ComputerEntry");

        //6.1. Початкові дані
        int limit = 8 + 4 * (variant % 5);
        Console.WriteLine($"Limit: {limit} GB");

        List<ComputerEntry> computers = new List<ComputerEntry>
        {
            new ComputerEntry("I-9-1", "Lenovo", "Windows 11", 24),
            new ComputerEntry("I-9-2", "Apple", "macOS", 16),
            new ComputerEntry("I-9-3", "Dell", "Ubuntu", 32),
            new ComputerEntry("I-9-4", "HP", "Windows 10", 8),
            new ComputerEntry("I-9-5", "Asus", "Windows 11", 32),
            new ComputerEntry("I-9-6", "Acer", "Linux Mint", 12),
            new ComputerEntry("I-9-7", "MSI", "Windows 11", 64),
            new ComputerEntry("I-9-8", "Huawei", "Windows 11", 16)
        };

        Console.WriteLine("\nAll records:");

        foreach (ComputerEntry computer in computers)
        {
            Console.WriteLine($"{computer.Code} | {computer.Manufacturer} | {computer.OperatingSystem} | {computer.RamGb} GB");
        }

        //6.2. Основний запит: відбір, порядок, представлення
        IEnumerable<string> methodQuery = computers
            .Where(computer => computer.RamGb >= limit)
            .OrderByDescending(computer => computer.RamGb)
            .ThenBy(computer => computer.Manufacturer)
            .Select(computer => $"{computer.Code} | {computer.Manufacturer} | {computer.RamGb} GB");

        Console.WriteLine($"\nComputers with RAM from {limit} GB (method syntax):");

        foreach (string line in methodQuery)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine($"Records in source list after query: {computers.Count}");

        //6.3. Підрахунок і пошук
        int selectedCount = computers.Count(computer => computer.RamGb >= limit);
        int maxRam = computers.Max(computer => computer.RamGb);

        Console.WriteLine($"\nSelected count: {selectedCount}");
        Console.WriteLine($"Max RAM: {maxRam} GB");

        ComputerEntry? found = computers.FirstOrDefault(computer => computer.Code == "I-9-3");

        if (found is null)
        {
            Console.WriteLine("I-9-3: not found");
        }
        else
        {
            Console.WriteLine($"I-9-3: found {found.Manufacturer}, {found.RamGb} GB");
        }

        ComputerEntry? missing = computers.FirstOrDefault(computer => computer.Code == "I-9-99");

        if (missing is null)
        {
            Console.WriteLine("I-9-99: not found");
        }
        else
        {
            Console.WriteLine($"I-9-99: found {missing.Manufacturer}, {missing.RamGb} GB");
        }

        //6.4. Той самий запит іншим синтаксисом
        IEnumerable<string> expressionQuery =
            from computer in computers
            where computer.RamGb >= limit
            orderby computer.RamGb descending, computer.Manufacturer
            select $"{computer.Code} | {computer.Manufacturer} | {computer.RamGb} GB";

        Console.WriteLine($"\nComputers with RAM from {limit} GB (query syntax):");

        foreach (string line in expressionQuery)
        {
            Console.WriteLine(line);
        }

        bool sameResult = methodQuery.SequenceEqual(expressionQuery);
        Console.WriteLine($"Both queries give the same result: {sameResult}");

        //6.5. Дослід із моментом виконання
        List<int> numbers = new List<int> { 1, 2, 3 };
        IEnumerable<int> deferred = numbers.Where(number => number >= 2);

        numbers.Add(4);
        Console.WriteLine("\nQuery after adding 4: " + string.Join(", ", deferred));

        List<int> saved = deferred.ToList();
        numbers.Add(5);

        Console.WriteLine("Saved list: " + string.Join(", ", saved));
        Console.WriteLine("Query after adding 5: " + string.Join(", ", deferred));

        Console.WriteLine("Conclusion: ToList() ran the query once and saved the result in a new list,");
        Console.WriteLine("but the query itself runs again on every foreach, so it also sees 5.");

        //10. Додаткове завдання Варіант А. Перші три результати
        IEnumerable<string> topThree = computers
            .Where(computer => computer.RamGb >= limit)
            .OrderByDescending(computer => computer.RamGb)
            .ThenBy(computer => computer.Manufacturer)
            .Take(3)
            .Select(computer => $"{computer.Code} | {computer.Manufacturer} | {computer.RamGb} GB");

        Console.WriteLine("\nTop 3 computers by RAM:");

        foreach (string line in topThree)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine("Conclusion: Take(3) goes after sorting, otherwise it would take the first three");
        Console.WriteLine("records of the source list, not the three with the most RAM.");
    }
}
