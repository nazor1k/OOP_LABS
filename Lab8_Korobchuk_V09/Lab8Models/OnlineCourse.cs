namespace Lab8Models;

public class OnlineCourse : Course
{
    public int VideoCount { get; }

    public OnlineCourse(string title, double durationHours, int videoCount)
        : base(title, durationHours)
    {
        VideoCount = videoCount;
    }

    public double CalculateAverageVideoMinutes()
    {
        return DurationHours * 60 / VideoCount;
    }

    public string GetInfo()
    {
        return $"{base.GetCommonDescription()}, videos: {VideoCount}";
    }
}
