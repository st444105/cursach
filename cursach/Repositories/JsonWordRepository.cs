using System.IO;
using System.Text;
using System.Text.Json;
using cursach.Models;

namespace cursach.Repositories;

public class JsonWordRepository : IWordRepository
{
    private readonly string _filePath;

    public JsonWordRepository()
        : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FrenchTrainer", "appdata.json"))
    {
    }

    public JsonWordRepository(string filePath)
    {
        _filePath = filePath;
    }

    public string FilePath => _filePath;

    public AppData Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                var initialData = Services.InitialData.Create();
                Save(initialData);
                return initialData;
            }

            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<AppData>(json);
            return Normalize(data);
        }
        catch (IOException)
        {
            return Services.InitialData.Create();
        }
        catch (JsonException)
        {
            return Services.InitialData.Create();
        }
    }

    public void Save(AppData data)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json, new UTF8Encoding(false));
    }

    public AppData LoadFrom(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<AppData>(json);
        if (data == null || data.Words == null)
        {
            throw new InvalidDataException("Некорректный формат JSON.");
        }
        return Normalize(data);
    }

    public void Export(string filePath, AppData data)
    {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json, new UTF8Encoding(false));
    }

    private static AppData Normalize(AppData? data)
    {
        var result = data ?? Services.InitialData.Create();
        result.Words ??= new List<Word>();
        result.Statistics ??= new Statistics();
        result.Statistics.CorrectAnswersByCategory ??= new Dictionary<string, int>();
        result.Statistics.WrongAnswersByCategory ??= new Dictionary<string, int>();

        result.Words = result.Words
            .Where(word => word != null)
            .Where(word => HasNoBrokenCharacters(word.Text)
                           && HasNoBrokenCharacters(word.Translation)
                           && HasNoBrokenCharacters(word.Category))
            .ToList();

        foreach (var initialWord in Services.InitialData.Create().Words)
        {
            var exists = result.Words.Any(word =>
                word.Category.Equals(initialWord.Category, StringComparison.OrdinalIgnoreCase)
                && word.Text.Equals(initialWord.Text, StringComparison.OrdinalIgnoreCase));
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
