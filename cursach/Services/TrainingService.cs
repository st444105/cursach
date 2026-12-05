using cursach.Models;

namespace cursach.Services;

public class TrainingService
{
    private readonly Random _random = new();

    public event EventHandler<bool>? AnswerSubmitted;

    public Statistics Statistics { get; private set; } = new();

    public Word? CurrentWord { get; private set; }

    public List<string> CurrentOptions { get; private set; } = new();

    public Word? SelectNextWord(IEnumerable<Word> words, string category)
    {
        var candidates = words.Where(word => word.Category == category).ToList();
        if (candidates.Count == 0)
        {
            CurrentWord = null;
            CurrentOptions.Clear();
            return null;
        }

        CurrentWord = candidates[_random.Next(candidates.Count)];
        var incorrectOptions = candidates
            .Where(word => word != CurrentWord)
            .Select(word => word.Translation)
            .Distinct()
            .OrderBy(_ => _random.Next())
            .Take(3)
            .ToList();

        if (incorrectOptions.Count < 3)
        {
            incorrectOptions = words
                .Select(word => word.Translation)
                .Where(translation => translation != CurrentWord.Translation)
                .Distinct()
                .OrderBy(_ => _random.Next())
                .Take(3)
                .ToList();
        }

        CurrentOptions = incorrectOptions
            .Concat(new[] { CurrentWord.Translation })
            .OrderBy(_ => _random.Next())
            .ToList();
        return CurrentWord;
    }

    public bool CheckAnswer(string answer)
    {
        var isCorrect = CurrentWord != null && answer == CurrentWord.Translation;
        if (isCorrect)
        {
            Statistics.CorrectAnswers++;
        }
        else
        {
            Statistics.WrongAnswers++;
        }

        AnswerSubmitted?.Invoke(this, isCorrect);
        return isCorrect;
    }

    public void SetStatistics(Statistics statistics)
    {
        Statistics = statistics;
    }
}
