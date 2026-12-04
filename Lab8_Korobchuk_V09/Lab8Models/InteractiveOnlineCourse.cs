namespace Lab8Models;

//10. Додаткове завдання Варіант А. Третій рівень ієрархії
public class InteractiveOnlineCourse : OnlineCourse
{
    public int QuizCount { get; }

    public InteractiveOnlineCourse(string title, double durationHours, int videoCount, int quizCount)
        : base(title, durationHours, videoCount)
    {
        QuizCount = quizCount;
    }

    public double CalculateHoursPerQuiz()
    {
        return DurationHours / QuizCount;
    }

    public string GetDetailedInfo()
    {
        return $"{base.GetInfo()}, quizzes: {QuizCount}";
    }
}
