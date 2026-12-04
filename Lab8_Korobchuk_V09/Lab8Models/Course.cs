namespace Lab8Models;

public class Course
{
    public string Title { get; }
    public double DurationHours { get; }

    public Course(string title, double durationHours)
    {
        Title = title;
        DurationHours = durationHours;
    }

    protected string GetCommonDescription()
    {
        return $"Title: {Title}, duration: {DurationHours:F1} h";
    }

    public string GetBaseInfo()
    {
        return GetCommonDescription();
    }
}
