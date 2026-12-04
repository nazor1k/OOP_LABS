using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //5.1. Підготовка проєкту
        int variant = 9;
        int length = 21;
        int minValue = -40;
        int maxValue = 40;
        int p = 12;

        //5.2. Обов’язкова частина 1. Загальні методи
        PrintStudentInfo("Korobchuk Nazar", "IPZ-21", variant);
        Console.WriteLine($"N = {length}, range = [{minValue}; {maxValue}], method type = D, P = {p}");

        int[] numbers = CreateRandomArray(length, minValue, maxValue, variant);

        Console.WriteLine();
        PrintArray("Array", numbers);

        Console.WriteLine($"Sum: {Sum(numbers)}");
        Console.WriteLine($"Average: {Average(numbers):F2}");
        Console.WriteLine($"Min: {FindMinimum(numbers)}");
        Console.WriteLine($"Max: {FindMaximum(numbers)}");

        //5.3. Обов’язкова частина 2. Індивідуальний метод
        //5.4. Два обов’язкові виклики індивідуального методу
        int[] selected = SelectInRange(numbers, p);

        Console.WriteLine($"\nElements from {-p} to {p}:");
        PrintSelected(selected);
        PrintArray("Array after method call", numbers);

        int[] testNumbers = { -15, -12, -5, 0, 7, 12, 13 };
        int[] testSelected = SelectInRange(testNumbers, p);

        Console.WriteLine();
        PrintArray("Test array", testNumbers);
        Console.WriteLine($"Elements from {-p} to {p}:");
        PrintSelected(testSelected);
        Console.WriteLine($"Sum: {Sum(testNumbers)}");
        Console.WriteLine($"Average: {Average(testNumbers):F2}");
        Console.WriteLine($"Min: {FindMinimum(testNumbers)}");
        Console.WriteLine($"Max: {FindMaximum(testNumbers)}");

        int[] emptyTestNumbers = { -40, 25, 13 };
        int[] emptyTestSelected = SelectInRange(emptyTestNumbers, p);

        Console.WriteLine();
        PrintArray("Test array", emptyTestNumbers);
        Console.WriteLine($"Elements from {-p} to {p}:");
        PrintSelected(emptyTestSelected);

        //5.5. Обов’язкова частина 3. Методи для тексту
        Console.Write("\nEnter text: ");
        string text = Console.ReadLine() ?? "";

        string normalizedText = RemoveExtraSpaces(text);

        Console.WriteLine($"Text: >{text}<");
        Console.WriteLine($"Without extra spaces: >{normalizedText}<");
        Console.WriteLine($"Words: {CountWords(text)}");

        //8. Додаткове завдання Варіант А. Перевантаження методу виведення
        Console.WriteLine();
        PrintResult("Sum", Sum(numbers));
        PrintResult("Average", Average(numbers));
        PrintResult("Min", FindMinimum(numbers));
        PrintResult("Max", FindMaximum(numbers));
        PrintResult($"Elements from {-p} to {p}", selected);
        PrintResult("Words", CountWords(text));
    }

    static void PrintStudentInfo(string fullName, string group, int variant)
    {
        Console.WriteLine("Lab work №5 Методи та декомпозиція програми в C#");
        Console.WriteLine($"Completed by: {fullName}");
        Console.WriteLine($"Group: {group}");
        Console.WriteLine($"Variant: {variant}");
    }

    static int[] CreateRandomArray(int length, int minValue, int maxValue, int seed)
    {
        int[] numbers = new int[length];
        Random random = new Random(seed);

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(minValue, maxValue + 1);
        }

        return numbers;
    }

    static void PrintArray(string title, int[] numbers)
    {
        Console.WriteLine($"{title}: {string.Join(", ", numbers)}");
    }

    static void PrintSelected(int[] selected)
    {
        if (selected.Length == 0)
        {
            Console.WriteLine("Result: empty array, length = 0");
            return;
        }

        PrintArray("Result", selected);
    }

    static int Sum(int[] numbers)
    {
        int sum = 0;

        foreach (int number in numbers)
        {
            sum += number;
        }

        return sum;
    }

    static double Average(int[] numbers)
    {
        return (double)Sum(numbers) / numbers.Length;
    }

    static int FindMinimum(int[] numbers)
    {
        int min = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < min)
            {
                min = numbers[i];
            }
        }

        return min;
    }

    static int FindMaximum(int[] numbers)
    {
        int max = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        return max;
    }

    //Тип D. Новий масив елементів від -P до P
    static int[] SelectInRange(int[] numbers, int p)
    {
        int count = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] >= -p && numbers[i] <= p)
            {
                count++;
            }
        }

        int[] result = new int[count];
        int index = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] >= -p && numbers[i] <= p)
            {
                result[index] = numbers[i];
                index++;
            }
        }

        return result;
    }

    static int CountWords(string text)
    {
        string normalizedText = RemoveExtraSpaces(text);
        string[] words = normalizedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return words.Length;
    }

    static string RemoveExtraSpaces(string text)
    {
        StringBuilder result = new StringBuilder();
        bool previousWasWhiteSpace = true;

        foreach (char symbol in text)
        {
            if (char.IsWhiteSpace(symbol))
            {
                if (!previousWasWhiteSpace)
                {
                    result.Append(' ');
                    previousWasWhiteSpace = true;
                }
            }
            else
            {
                result.Append(symbol);
                previousWasWhiteSpace = false;
            }
        }

        if (result.Length > 0 && result[result.Length - 1] == ' ')
        {
            result.Length--;
        }

        return result.ToString();
    }

    static void PrintResult(string title, int value)
    {
        Console.WriteLine($"{title}: {value}");
    }

    static void PrintResult(string title, double value)
    {
        Console.WriteLine($"{title}: {value:F2}");
    }

    static void PrintResult(string title, int[] values)
    {
        Console.WriteLine($"{title}: {string.Join(", ", values)}");
    }
}
