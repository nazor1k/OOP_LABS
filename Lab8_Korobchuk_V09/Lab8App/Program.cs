using System.Text;
using Lab8Models;

namespace Lab8App;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        //6.4. Робота в Program.cs
        Console.WriteLine("Lab work №8 Успадковування класів у C#");
        Console.WriteLine("Completed by: Korobchuk Nazar");
        Console.WriteLine("Group: IPZ-21");
        Console.WriteLine("Variant: 9");
        Console.WriteLine("Hierarchy type: I. Courses, P = 9");

        Console.WriteLine("\nClass hierarchy:");
        Console.WriteLine("Course");
        Console.WriteLine("|- OnlineCourse");
        Console.WriteLine("|  `- InteractiveOnlineCourse");
        Console.WriteLine("`- ClassroomCourse [sealed]");

        OnlineCourse onlineCourse = new OnlineCourse("Онлайн-курс 9", 29, 19);

        ClassroomCourse classroomCourse = new ClassroomCourse("Аудиторний курс 9", 39, 17);

        Console.WriteLine("\nInherited method of base class:");
        Console.WriteLine(onlineCourse.GetBaseInfo());
        Console.WriteLine(classroomCourse.GetBaseInfo());

        Console.WriteLine("\nFull info of derived classes:");
        Console.WriteLine(onlineCourse.GetInfo());
        Console.WriteLine($"Average video length: {onlineCourse.CalculateAverageVideoMinutes():F2} min");

        Console.WriteLine(classroomCourse.GetInfo());
        Console.WriteLine($"Average lesson length: {classroomCourse.CalculateAverageLessonHours():F2} h");

        Course baseReference = onlineCourse;

        Console.WriteLine("\nCall through base reference:");
        Console.WriteLine(baseReference.GetBaseInfo());

        // baseReference.CalculateAverageVideoMinutes() не скомпілюється: у класі Course такого методу немає.

        //10. Додаткове завдання Варіант А. Третій рівень ієрархії
        InteractiveOnlineCourse interactiveCourse = new InteractiveOnlineCourse("Інтерактивний курс 9", 29, 19, 6);

        Console.WriteLine("\nThird level class:");
        Console.WriteLine(interactiveCourse.GetBaseInfo());
        Console.WriteLine(interactiveCourse.GetDetailedInfo());
        Console.WriteLine($"Average video length: {interactiveCourse.CalculateAverageVideoMinutes():F2} min");
        Console.WriteLine($"Hours per quiz: {interactiveCourse.CalculateHoursPerQuiz():F2} h");
    }
}
