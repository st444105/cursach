namespace cursach.Models;

public class Statistics
{
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }

    public int TotalAnswers => CorrectAnswers + WrongAnswers;

    public double AccuracyPercent => TotalAnswers == 0 ? 0 : CorrectAnswers * 100.0 / TotalAnswers;
}
