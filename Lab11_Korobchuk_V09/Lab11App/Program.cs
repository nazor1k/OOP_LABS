using System.Text;
using Lab11Models;

namespace Lab11App;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //6.6. Що показати в результаті
        Console.WriteLine("Lab work №11 Делегати, лямбда-вирази й події в C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        int variant = 9;
        Console.WriteLine($"Variant: {variant}");
        Console.WriteLine("Situation type: I. Support service, indicator: resolved requests");

        //6.1. Одна ситуація для всіх частин роботи
        int threshold = 5 + variant;
        int last = threshold + 2;
        Console.WriteLine($"Threshold: {threshold}, last: {last}");

        //6.2. Делегат і два названі методи
        StatusReporter reporter = new StatusReporter("requests");

        ValueHandler extraHandler = value => Console.WriteLine($"Extra: notify the support lead about {value} requests");

        //6.3. Ланцюжок делегата
        ValueHandler? actions = reporter.PrintShort;
        actions += reporter.PrintDetailed;
        actions += extraHandler;

        Console.WriteLine("\nDELEGATE: three methods");
        actions?.Invoke(threshold);

        actions -= reporter.PrintDetailed;

        Console.WriteLine("\nDELEGATE: after removing PrintDetailed");
        actions?.Invoke(threshold);

        //6.4. Джерело події
        //6.5. Підписка та відписка від події
        ProgressCounter counter = new ProgressCounter();
        counter.ThresholdReached += reporter.PrintShort;
        counter.ThresholdReached += reporter.PrintDetailed;
        counter.ThresholdReached += extraHandler;

        Console.WriteLine("\nEVENT: three subscribers");
        counter.CountTo(last, threshold);

        counter.ThresholdReached -= reporter.PrintDetailed;

        Console.WriteLine("\nEVENT: after unsubscribing PrintDetailed");
        counter.CountTo(last, threshold);

        counter.ThresholdReached -= reporter.PrintShort;
        counter.ThresholdReached -= extraHandler;

        Console.WriteLine("\nEVENT: no subscribers");
        counter.CountTo(last, threshold);
        Console.WriteLine("No handlers were called.");

        Console.WriteLine("\nConclusion: ProgressCounter decides when to raise the event,");
        Console.WriteLine("subscribers decide how to react to it.");

        //10. Додаткове завдання Варіант А. Третій названий обробник
        counter.ThresholdReached += reporter.PrintShort;
        counter.ThresholdReached += AuditReporter.PrintAudit;

        Console.WriteLine("\nEVENT: PrintShort and PrintAudit");
        counter.CountTo(last, threshold);

        counter.ThresholdReached -= AuditReporter.PrintAudit;

        Console.WriteLine("\nEVENT: after unsubscribing PrintAudit");
        counter.CountTo(last, threshold);

        Console.WriteLine("\nConclusion: PrintAudit is static, but it also takes int and returns void,");
        Console.WriteLine("so it matches ValueHandler. First run - 2 messages, second run - 1 message.");
    }
}
