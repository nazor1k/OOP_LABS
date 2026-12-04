using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

//5.1. Підготовка
const double A = 0.9;
const double B = -1.2;
const double P = -1.0;
const double Q = 2.0;
const double Start = -3.1;
const double Step = 0.4;
const int Count = 17;

//5.2. Обов’язкова частина 1. Обчислення одного значення
Console.WriteLine("Lab work №2 Умовні конструкції та цикли в C#");
Console.WriteLine("Completed by: Korobchuk Nazar");
Console.WriteLine("Group: IPZ-21");
Console.WriteLine("Variant: 9");

Console.WriteLine("\nScheme A:");
Console.WriteLine("  y = a * x^2 + b,          x < p");
Console.WriteLine("  y = sqrt(|x| + a),        p <= x < q");
Console.WriteLine("  y = (x + b) / (1 + |x|),  x >= q\n");
Console.WriteLine($"a = {A}, b = {B}, p = {P}, q = {Q}");
Console.WriteLine($"start = {Start}, step = {Step}, count = {Count}");

Console.Write("\nEnter x: ");
double x;

while (!double.TryParse(Console.ReadLine()?.Replace(',', '.'), out x))
{
    Console.Write("Error. Enter x again: ");
}

double y;

if (x < P)
{
    y = A * Math.Pow(x, 2) + B;
}
else if (x < Q)
{
    y = Math.Sqrt(Math.Abs(x) + A);
}
else
{
    y = (x + B) / (1 + Math.Abs(x));
}

Console.WriteLine($"x = {x:F3}; y = {y:F3}");

//5.3. Обов’язкова частина 2. Таблиця значень
int positiveCount = 0;

Console.WriteLine("\n  №        x          y");
Console.WriteLine("-----------------------");

for (int i = 0; i < Count; i++)
{
    double currentX = Start + i * Step;
    double currentY;

    if (currentX < P)
    {
        currentY = A * Math.Pow(currentX, 2) + B;
    }
    else if (currentX < Q)
    {
        currentY = Math.Sqrt(Math.Abs(currentX) + A);
    }
    else
    {
        currentY = (currentX + B) / (1 + Math.Abs(currentX));
    }

    Console.WriteLine($"{i + 1,3} {currentX,8:F3} {currentY,10:F3}");

    if (currentY > 0)
    {
        positiveCount++;
    }
}

Console.WriteLine("-----------------------");
Console.WriteLine($"Positive values: {positiveCount} of {Count}");

//8. Додаткове завдання Варіант А. Меню програми
string? command;

do
{
    Console.WriteLine("\n1 - calculate one value");
    Console.WriteLine("2 - build table");
    Console.WriteLine("0 - exit");
    Console.Write("Enter your choice: ");
    command = Console.ReadLine();

    switch (command)
    {
        case "1":
            Console.Write("\nEnter x: ");
            double menuX;

            while (!double.TryParse(Console.ReadLine()?.Replace(',', '.'), out menuX))
            {
                Console.Write("Error! Enter x again: ");
            }

            double menuY;

            if (menuX < P)
            {
                menuY = A * Math.Pow(menuX, 2) + B;
            }
            else if (menuX < Q)
            {
                menuY = Math.Sqrt(Math.Abs(menuX) + A);
            }
            else
            {
                menuY = (menuX + B) / (1 + Math.Abs(menuX));
            }

            Console.WriteLine($"x = {menuX:F3}; y = {menuY:F3}");
            break;

        case "2":
            int menuPositiveCount = 0;

            Console.WriteLine("\n  №        x          y");
            Console.WriteLine("-----------------------");

            for (int i = 0; i < Count; i++)
            {
                double tableX = Start + i * Step;
                double tableY;

                if (tableX < P)
                {
                    tableY = A * Math.Pow(tableX, 2) + B;
                }
                else if (tableX < Q)
                {
                    tableY = Math.Sqrt(Math.Abs(tableX) + A);
                }
                else
                {
                    tableY = (tableX + B) / (1 + Math.Abs(tableX));
                }

                Console.WriteLine($"{i + 1,3} {tableX,8:F3} {tableY,10:F3}");

                if (tableY > 0)
                {
                    menuPositiveCount++;
                }
            }

            Console.WriteLine("-----------------------");
            Console.WriteLine($"Positive values: {menuPositiveCount} of {Count}");
            break;

        case "0":
            Console.WriteLine("Bye!");
            break;

        default:
            Console.WriteLine("Unknown command, please try again.");
            break;
    }
} while (command != "0");