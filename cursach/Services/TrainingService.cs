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
        var candidates = words
            .Where(word => word.Category == category && !word.IsLearned)
            .ToList();
        if (candidates.Count == 0)
        {
            CurrentWord = null;
            CurrentOptions.Clear();
            return null;
        }

        CurrentWord = candidates[_random.Next(candidates.Count)];
        var allCategoryWords = words.Where(word => word.Category == category).ToList();
        var incorrectOptions = allCategoryWords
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
            .Distinct()
            .OrderBy(_ => _random.Next())
            .ToList();
        return CurrentWord;
    }

    public bool CheckAnswer(string answer, string category)
    {
        var isCorrect = CurrentWord != null && answer == CurrentWord.Translation;
        if (isCorrect)
        {
            Statistics.CorrectAnswers++;
            Statistics.CorrectAnswersByCategory[category] = Statistics.GetCorrectAnswers(category) + 1;
            CurrentWord!.IsLearned = true;
        }
        else
        {
            Statistics.WrongAnswers++;
            Statistics.WrongAnswersByCategory[category] = Statistics.GetWrongAnswers(category) + 1;
        }

        AnswerSubmitted?.Invoke(this, isCorrect);
        return isCorrect;
    }

    public void SetStatistics(Statistics statistics)
    {
        Statistics = statistics;
        Statistics.CorrectAnswersByCategory ??= new Dictionary<string, int>();
        Statistics.WrongAnswersByCategory ??= new Dictionary<string, int>();
    }
}
