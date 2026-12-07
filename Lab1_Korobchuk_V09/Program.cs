using System.Text;

namespace Lab1_Korobchuk_V09;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        if (!ShowStudentInfo(out int variant))
        {
            return;
        }

        if (!CalculateFormula(variant))
        {
            return;
        }

        PlayGuessGame();
    }

    //6.1. Обов'язкова частина 1. Інформація про студента
    static bool ShowStudentInfo(out int variant)
    {
        Console.WriteLine("Lab work №1 Перша консольна програма мовою C#: введення, виведення та математичні обчислення");

        Console.Write("Enter surname and name: ");
        string? fullName = Console.ReadLine();

        Console.Write("Enter your group name: ");
        string? groupName = Console.ReadLine();

        Console.Write("Enter your variant number: ");
        string? variantStr = Console.ReadLine();
        if (!int.TryParse(variantStr, out variant))
        {
            Console.WriteLine($"'{variantStr}' is not a number.");
            return false;
        }

        Console.WriteLine($"\nCompleted by: {fullName}");
        Console.WriteLine($"Group: {groupName}");
        Console.WriteLine($"Variant: {variant}");
        return true;
    }

    //6.2 - 6.3. Обов'язкова частина 2. Формула за варіантом
    static bool CalculateFormula(int variant)
    {
        Console.Write("\nEnter x: ");
        string? xStr = Console.ReadLine();
        if (!double.TryParse(xStr, out double x))
        {
            Console.WriteLine($"'{xStr}' is not a number.");
            return false;
        }

        Console.Write("Enter z: ");
        string? zStr = Console.ReadLine();
        if (!double.TryParse(zStr, out double z))
        {
            Console.WriteLine($"'{zStr}' is not a number.");
            return false;
        }

        double root = Math.Sqrt(Math.Abs(x * z));
        double sin = Math.Sin(x);
        double y = Math.Round(root + sin, 3);

        Console.WriteLine($"\nVariant: {variant}");
        Console.WriteLine($"x = {x}, z = {z}");
        Console.WriteLine($"y = {y:F4}");
        return true;
    }

    //8.5. Додаткове завдання, варіант В: гра "Вгадай число"
    static void PlayGuessGame()
    {
        Console.WriteLine("\nGame: guess the number from 1 to 100.\n");

        Random random = new Random();
        int secretNumber = random.Next(1, 101);
        int attempts = 0;
        bool isGuessed = false;
        string history = "";

        while (!isGuessed)
        {
            WriteLineColored($"Try {attempts + 1}", ConsoleColor.DarkMagenta);
            WriteColored("Your number: ", ConsoleColor.Green);

            string? guessStr = Console.ReadLine();
            if (guessStr == null)
            {
                break;
            }

            if (!int.TryParse(guessStr, out int guess))
            {
                WriteLineColored($"Error: '{guessStr}' is not a number. Try again.", ConsoleColor.Red);
                continue;
            }

            attempts++;
            string result;
            ConsoleColor resultColor;
            if (guess < secretNumber)
            {
                result = "The secret number is bigger.";
                resultColor = ConsoleColor.Yellow;
            }
            else if (guess > secretNumber)
            {
                result = "The secret number is smaller.";
                resultColor = ConsoleColor.Yellow;
            }
            else
            {
                result = "Correct!";
                resultColor = ConsoleColor.Green;
                isGuessed = true;
            }

            WriteLineColored($"Result: {result}", resultColor, ConsoleColor.DarkGray);

            history += $"{attempts,-10}{guess,-10}{result}\n";
        }

        if (isGuessed)
        {
            WriteLineColored($"\n{"Try",-10}{"Number",-10}Result", ConsoleColor.Cyan);
            Console.Write(history);
            WriteLineColored($"\nYou guessed the number in {attempts} tries.", ConsoleColor.Green, ConsoleColor.DarkGray);
        }
    }

    static void WriteColored(string? text, ConsoleColor foreground, ConsoleColor? background = null)
    {
        Console.ForegroundColor = foreground;
        if (background.HasValue)
        {
            Console.BackgroundColor = background.Value;
        }

        Console.Write(text);
        Console.ResetColor();
    }

    static void WriteLineColored(string? text, ConsoleColor foreground, ConsoleColor? background = null)
    {
        WriteColored(text, foreground, background);
        Console.WriteLine();
    }
}