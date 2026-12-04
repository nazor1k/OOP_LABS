using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

//5.1. Підготовка
const int Variant = 9;
const int Length = 16;
const int MinValue = -30;
const int MaxValue = 30;
const int P = 8;
const int Rows = 3;
const int Columns = 4;

Console.WriteLine("Lab work №3 Одновимірні та двовимірні масиви в C#");
Console.WriteLine("Completed by: Korobchuk Nazar");
Console.WriteLine("Group: IPZ-21");
Console.WriteLine($"Variant: {Variant}");
Console.WriteLine($"N = {Length}, range = [{MinValue}; {MaxValue}], operation type = D, P = {P}");

//5.2. Обов’язкова частина 1. Одновимірний масив
int[] numbers = new int[Length];
Random random = new Random(Variant);

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = random.Next(MinValue, MaxValue + 1);
}

Console.WriteLine("\nInitial array:");

for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine($"{i,3}: {numbers[i],5}");
}

int sum = 0;
int min = numbers[0];
int max = numbers[0];
int minIndex = 0;
int maxIndex = 0;

for (int i = 0; i < numbers.Length; i++)
{
    sum += numbers[i];

    if (numbers[i] < min)
    {
        min = numbers[i];
        minIndex = i;
    }

    if (numbers[i] > max)
    {
        max = numbers[i];
        maxIndex = i;
    }
}

double average = (double)sum / numbers.Length;

Console.WriteLine($"\nSum: {sum}");
Console.WriteLine($"Average: {average:F2}");
Console.WriteLine($"Min: {min}; index: {minIndex}");
Console.WriteLine($"Max: {max}; index: {maxIndex}");

//5.3. Тип D. Елементи в межах від -P до P включно
int selectedCount = 0;
int selectedMin = 0;
int selectedMax = 0;

foreach (int number in numbers)
{
    if (number >= -P && number <= P)
    {
        if (selectedCount == 0 || number < selectedMin)
        {
            selectedMin = number;
        }

        if (selectedCount == 0 || number > selectedMax)
        {
            selectedMax = number;
        }

        selectedCount++;
    }
}

if (selectedCount > 0)
{
    Console.WriteLine($"\nElements from {-P} to {P}: {selectedCount}");
    Console.WriteLine($"Their min: {selectedMin}");
    Console.WriteLine($"Their max: {selectedMax}");
}
else
{
    Console.WriteLine($"\nThere are no elements from {-P} to {P}.");
}

Array.Sort(numbers);

Console.WriteLine("\nSorted array:");
Console.WriteLine(string.Join(", ", numbers));

//5.4. Обов’язкова частина 2. Двовимірний масив
int[,] matrix = new int[Rows, Columns];

Console.WriteLine("\nMatrix:");

for (int row = 0; row < matrix.GetLength(0); row++)
{
    for (int col = 0; col < matrix.GetLength(1); col++)
    {
        matrix[row, col] = random.Next(MinValue, MaxValue + 1);
        Console.Write($"{matrix[row, col],5}");
    }

    Console.WriteLine();
}

int largestRowIndex = 0;
int largestRowSum = 0;

Console.WriteLine();

for (int row = 0; row < matrix.GetLength(0); row++)
{
    int rowSum = 0;

    for (int col = 0; col < matrix.GetLength(1); col++)
    {
        rowSum += matrix[row, col];
    }

    Console.WriteLine($"Row {row} sum: {rowSum}");

    if (row == 0 || rowSum > largestRowSum)
    {
        largestRowSum = rowSum;
        largestRowIndex = row;
    }
}

Console.WriteLine($"Largest sum {largestRowSum} in row with index {largestRowIndex}");

//8. Додаткове завдання Варіант А. Розворот масиву власним циклом
Console.WriteLine("\nArray before reverse:");
Console.WriteLine(string.Join(", ", numbers));

for (int i = 0; i < numbers.Length / 2; i++)
{
    int tmp = numbers[i];
    numbers[i] = numbers[numbers.Length - 1 - i];
    numbers[numbers.Length - 1 - i] = tmp;
}

Console.WriteLine("Array after reverse:");
Console.WriteLine(string.Join(", ", numbers));
