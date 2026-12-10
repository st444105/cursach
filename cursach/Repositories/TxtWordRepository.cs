using System.IO;
using System.Text;
using cursach.Models;

namespace cursach.Repositories;

public class TxtWordRepository : WordRepositoryBase
{
    public TxtWordRepository()
        : base(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FrenchTrainer", "appdata.txt"))
    {
    }

    public TxtWordRepository(string filePath)
        : base(filePath)
    {
    }

    public override AppData LoadFrom(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл TXT не найден.", filePath);
        }

        var data = new AppData();
        var lines = File.ReadAllLines(filePath);
        var section = string.Empty;

        foreach (var line in lines)
        {
            if (line == "[Statistics]" || line == "[Words]"
                || line == "[CorrectAnswersByCategory]" || line == "[WrongAnswersByCategory]")
            {
                section = line;
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (section == "[Statistics]")
            {
                var separator = line.IndexOf('=');
                if (separator <= 0)
                {
                    continue;
                }

                var name = line.Substring(0, separator);
                var value = line.Substring(separator + 1);
                if (name == "CorrectAnswers")
                {
                    int.TryParse(value, out var correctAnswers);
                    data.Statistics.CorrectAnswers = correctAnswers;
                }
                else if (name == "WrongAnswers")
                {
                    int.TryParse(value, out var wrongAnswers);
                    data.Statistics.WrongAnswers = wrongAnswers;
                }
            }
            else if (section == "[CorrectAnswersByCategory]")
            {
                AddCategoryValue(data.Statistics.CorrectAnswersByCategory, line);
            }
            else if (section == "[WrongAnswersByCategory]")
            {
                AddCategoryValue(data.Statistics.WrongAnswersByCategory, line);
            }
            else if (section == "[Words]")
            {
                var fields = line.Split('|');
                if (fields.Length != 4)
                {
                    throw new InvalidDataException("Некорректный формат TXT.");
                }

                bool.TryParse(Unescape(fields[3]), out var isLearned);
                data.Words.Add(new Word
                {
                    Text = Unescape(fields[0]),
                    Translation = Unescape(fields[1]),
                    Category = Unescape(fields[2]),
                    IsLearned = isLearned
                });
            }
        }

        if (data.Words.Count == 0 && !ContainsSection(lines, "[Words]"))
        {
            throw new InvalidDataException("Некорректный формат TXT.");
        }

        return Normalize(data);
    }

    public override void Export(string filePath, AppData data)
    {
        var lines = new List<string>();
        lines.Add("[Statistics]");
        lines.Add("CorrectAnswers=" + data.Statistics.CorrectAnswers);
        lines.Add("WrongAnswers=" + data.Statistics.WrongAnswers);

        lines.Add(string.Empty);
        lines.Add("[CorrectAnswersByCategory]");
        if (data.Statistics.CorrectAnswersByCategory != null)
        {
            foreach (var item in data.Statistics.CorrectAnswersByCategory)
            {
                lines.Add(Escape(item.Key) + "|" + item.Value);
            }
        }

        lines.Add(string.Empty);
        lines.Add("[WrongAnswersByCategory]");
        if (data.Statistics.WrongAnswersByCategory != null)
        {
            foreach (var item in data.Statistics.WrongAnswersByCategory)
            {
                lines.Add(Escape(item.Key) + "|" + item.Value);
            }
        }

        lines.Add(string.Empty);
        lines.Add("[Words]");
        foreach (var word in data.Words)
        {
            if (word != null)
            {
                lines.Add(Escape(word.Text) + "|" + Escape(word.Translation) + "|"
                    + Escape(word.Category) + "|" + word.IsLearned);
            }
        }

        CreateDirectoryForFile(filePath);
        File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
    }

    private static void CreateDirectoryForFile(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static void AddCategoryValue(Dictionary<string, int> values, string line)
    {
        var separator = line.LastIndexOf('|');
        if (separator <= 0)
        {
            throw new InvalidDataException("Некорректный формат TXT.");
        }

        var category = Unescape(line.Substring(0, separator));
        var valueText = line.Substring(separator + 1);
        if (int.TryParse(valueText, out var value))
        {
            values[category] = value;
        }
    }

    private static bool ContainsSection(IEnumerable<string> lines, string section)
    {
        foreach (var line in lines)
        {
            if (line == section)
            {
                return true;
            }
        }
        return false;
    }

    private static string Escape(string value)
    {
        if (value == null)
        {
            return string.Empty;
        }

        var result = new StringBuilder();
        foreach (var character in value)
        {
            if (character == '\\')
            {
                result.Append("\\\\");
            }
            else if (character == '|')
            {
                result.Append("\\p");
            }
            else if (character == '\r')
            {
                result.Append("\\r");
            }
            else if (character == '\n')
            {
                result.Append("\\n");
            }
            else
            {
                result.Append(character);
            }
        }
        return result.ToString();
    }

    private static string Unescape(string value)
    {
        var result = new StringBuilder();
        for (var i = 0; i < value.Length; i++)
        {
            if (value[i] == '\\' && i + 1 < value.Length)
            {
                i++;
                if (value[i] == 'p')
                {
                    result.Append('|');
                }
                else if (value[i] == 'r')
                {
                    result.Append('\r');
                }
                else if (value[i] == 'n')
                {
                    result.Append('\n');
                }
                else
                {
                    result.Append(value[i]);
                }
            }
            else
            {
                result.Append(value[i]);
            }
        }
        return result.ToString();
    }
}
