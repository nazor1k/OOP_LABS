using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

//5.1. Підготовка
const int Variant = 9;

Console.WriteLine("Lab work №4 Текстові рядки та символи в C#");
Console.WriteLine("Completed by: Korobchuk Nazar");
Console.WriteLine("Group: IPZ-21");
Console.WriteLine($"Variant: {Variant}");
Console.WriteLine("Task: write all characters in reverse order and check if the result matches the original text");

//5.2. Обов’язкова частина 1. Загальний аналіз тексту
Console.Write("\nEnter text: ");
string text = Console.ReadLine() ?? "";

if (string.IsNullOrWhiteSpace(text))
{
    Console.WriteLine("Text must not be empty.");
    return;
}

Console.WriteLine($"\nText: {text}");
Console.WriteLine($"Length: {text.Length}");
Console.WriteLine($"First symbol: '{text[0]}', index 0");
Console.WriteLine($"Last symbol: '{text[text.Length - 1]}', index {text.Length - 1}");

int letterCount = 0;
int digitCount = 0;
int whiteSpaceCount = 0;
int punctuationCount = 0;
int upperCount = 0;
int lowerCount = 0;

foreach (var symbol in text)
{
    if (char.IsLetter(symbol))
    {
        letterCount++;
    }

    if (char.IsDigit(symbol))
    {
        digitCount++;
    }

    if (char.IsWhiteSpace(symbol))
    {
        whiteSpaceCount++;
    }

    if (char.IsPunctuation(symbol))
    {
        punctuationCount++;
    }

    if (char.IsUpper(symbol))
    {
        upperCount++;
    }

    if (char.IsLower(symbol))
    {
        lowerCount++;
    }
}

Console.WriteLine($"\nLetters: {letterCount}");
Console.WriteLine($"Digits: {digitCount}");
Console.WriteLine($"White spaces: {whiteSpaceCount}");
Console.WriteLine($"Punctuation: {punctuationCount}");
Console.WriteLine($"Upper letters: {upperCount}");
Console.WriteLine($"Lower letters: {lowerCount}");

string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine($"\nWords: {words.Length}");

for (int i = 0; i < words.Length; i++)
{
    Console.WriteLine($"{i + 1}) {words[i]} - {words[i].Length} symbols");
}

//5.3. Обов’язкова частина 2. Індивідуальне перетворення
StringBuilder result = new StringBuilder();

for (int i = text.Length - 1; i >= 0; i--)
{
    result.Append(text[i]);
}

string reversedText = result.ToString();

Console.WriteLine($"\nOriginal text: {text}");
Console.WriteLine($"Reversed text: {reversedText}");

if (reversedText == text)
{
    Console.WriteLine("Result matches the original text.");
}
else
{
    Console.WriteLine("Result does not match the original text.");
}
