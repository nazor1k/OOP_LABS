namespace Lab8Models;

public sealed class ClassroomCourse : Course
{
    public int LessonCount { get; }

    public ClassroomCourse(string title, double durationHours, int lessonCount)
        : base(title, durationHours)
    {
        LessonCount = lessonCount;
    }

    public double CalculateAverageLessonHours()
    {
        return DurationHours / LessonCount;
    }

    public string GetInfo()
    {
        return $"{base.GetCommonDescription()}, lessons: {LessonCount}";
    }
}
