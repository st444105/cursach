using cursach.Models;
using cursach.Services;

namespace cursach.Repositories;

internal static class AppDataNormalizer
{
    public static AppData Normalize(AppData? data)
    {
        var result = data ?? InitialData.Create();
        if (result.Words == null)
        {
            result.Words = new List<Word>();
        }
        if (result.Statistics == null)
        {
            result.Statistics = new Statistics();
        }
        if (result.Statistics.CorrectAnswersByCategory == null)
        {
            result.Statistics.CorrectAnswersByCategory = new Dictionary<string, int>();
        }
        if (result.Statistics.WrongAnswersByCategory == null)
        {
            result.Statistics.WrongAnswersByCategory = new Dictionary<string, int>();
        }

        var validWords = new List<Word>();
        foreach (var word in result.Words)
        {
            if (word != null
                && HasNoBrokenCharacters(word.Text)
                && HasNoBrokenCharacters(word.Translation)
                && HasNoBrokenCharacters(word.Category))
            {
                validWords.Add(word);
            }
        }
        result.Words = validWords;

        var initialWords = InitialData.Create().Words;
        foreach (var initialWord in initialWords)
        {
            var exists = false;
            foreach (var word in result.Words)
            {
                if (word.Category.Equals(initialWord.Category, StringComparison.OrdinalIgnoreCase)
                    && word.Text.Equals(initialWord.Text, StringComparison.OrdinalIgnoreCase))
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                result.Words.Add(initialWord);
            }
        }

        return result;
    }

    private static bool HasNoBrokenCharacters(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && !value.Contains('\uFFFD');
    }
}
