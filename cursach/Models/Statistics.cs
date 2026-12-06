namespace cursach.Models;

public class Statistics
{
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public Dictionary<string, int> CorrectAnswersByCategory { get; set; } = new();
    public Dictionary<string, int> WrongAnswersByCategory { get; set; } = new();

    public int TotalAnswers => CorrectAnswers + WrongAnswers;

    public double AccuracyPercent => TotalAnswers == 0 ? 0 : CorrectAnswers * 100.0 / TotalAnswers;

    public int GetCorrectAnswers(string category)
    {
        return CorrectAnswersByCategory.TryGetValue(category, out var value) ? value : 0;
    }

    public int GetWrongAnswers(string category)
    {
        return WrongAnswersByCategory.TryGetValue(category, out var value) ? value : 0;
    }

    public void ResetCategory(string category)
    {
        var correct = GetCorrectAnswers(category);
        var wrong = GetWrongAnswers(category);
        CorrectAnswers = Math.Max(0, CorrectAnswers - correct);
        WrongAnswers = Math.Max(0, WrongAnswers - wrong);
        CorrectAnswersByCategory.Remove(category);
        WrongAnswersByCategory.Remove(category);
    }
}
