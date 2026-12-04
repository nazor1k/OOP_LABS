using System.Text;
using Lab10Models;

namespace Lab10App;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //6.7. Що вивести на екран
        Console.WriteLine("Lab work №10 Узагальнення і колекції в C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        Console.WriteLine("Variant: 9");
        Console.WriteLine("Data type: I. ComputerEntry");

        //6.1. Один набір даних для всіх колекцій
        ComputerEntry[] computers =
        {
            new ComputerEntry("I-9-1", "Lenovo", "Windows 11", 24),
            new ComputerEntry("I-9-2", "Apple", "macOS", 16),
            new ComputerEntry("I-9-3", "Dell", "Ubuntu", 8)
        };

        Catalog<ComputerEntry> catalog = new Catalog<ComputerEntry>();
        Queue<ComputerEntry> queue = new Queue<ComputerEntry>();
        Stack<ComputerEntry> stack = new Stack<ComputerEntry>();
        Dictionary<string, ComputerEntry> computersByCode = new Dictionary<string, ComputerEntry>();

        foreach (ComputerEntry computer in computers)
        {
            catalog.Add(computer);
            queue.Enqueue(computer);
            stack.Push(computer);
            computersByCode.Add(computer.Code, computer);
        }

        //6.4. Робота зі списком
        Console.WriteLine("\nCATALOG: List<T> inside Catalog<T>");
        Console.WriteLine($"Count: {catalog.Count}");
        catalog.PrintAll();
        Console.WriteLine($"First by index: {catalog.GetAt(0).Code}");
        Console.WriteLine($"Code I-9-2 exists: {catalog.ContainsCode("I-9-2")}");
        Console.WriteLine($"Code I-9-99 exists: {catalog.ContainsCode("I-9-99")}");

        //6.5. Робота з чергою та стеком
        Console.WriteLine("\nQUEUE: FIFO");
        Console.WriteLine($"Count before removing: {queue.Count}");
        Console.WriteLine($"First without removing: {queue.Peek().Code}");
        Console.WriteLine($"Removed: {queue.Dequeue().Code}");
        Console.WriteLine($"Count after removing: {queue.Count}");

        foreach (ComputerEntry computer in queue)
        {
            Console.WriteLine($"Left: {computer.Code}");
        }

        Console.WriteLine("\nSTACK: LIFO");
        Console.WriteLine($"Count before removing: {stack.Count}");
        Console.WriteLine($"Top without removing: {stack.Peek().Code}");
        Console.WriteLine($"Removed: {stack.Pop().Code}");
        Console.WriteLine($"Count after removing: {stack.Count}");

        foreach (ComputerEntry computer in stack)
        {
            Console.WriteLine($"Left: {computer.Code}");
        }

        //6.6. Робота зі словником
        Console.WriteLine("\nDICTIONARY: search by code");
        Console.WriteLine($"Count: {computersByCode.Count}");

        if (computersByCode.TryGetValue("I-9-2", out ComputerEntry? foundComputer))
        {
            Console.WriteLine($"Found: {foundComputer.GetInfo()}");
        }
        else
        {
            Console.WriteLine("I-9-2: Record not found");
        }

        if (computersByCode.TryGetValue("I-9-99", out ComputerEntry? missingComputer))
        {
            Console.WriteLine($"Found: {missingComputer.GetInfo()}");
        }
        else
        {
            Console.WriteLine("I-9-99: Record not found");
        }

        Console.WriteLine("\nConclusion: queue removed I-9-1 first (FIFO), stack removed I-9-3 first (LIFO).");
        Console.WriteLine("Both got the same objects in the same order, the difference is only the removal rule.");
        Console.WriteLine("Dictionary is used to find a record by its code, not to keep an order.");

        //10. Додаткове завдання Варіант А. Вилучення запису з каталогу
        Console.WriteLine("\nRemove from catalog:");
        Console.WriteLine($"Removed I-9-2: {catalog.RemoveByCode("I-9-2")}");
        Console.WriteLine($"Removed I-9-99: {catalog.RemoveByCode("I-9-99")}");
        Console.WriteLine($"Count after removing: {catalog.Count}");
        catalog.PrintAll();
    }
}
