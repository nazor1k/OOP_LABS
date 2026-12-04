namespace Lab11Models;

//10. Додаткове завдання Варіант А. Третій названий обробник
public class AuditReporter
{
    public static void PrintAudit(int value)
    {
        Console.WriteLine($"Audit: record about {value} resolved requests saved to the log");
    }
}
