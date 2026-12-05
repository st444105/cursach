using System.IO;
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
                return Services.InitialData.Create();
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
        File.WriteAllText(_filePath, json);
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
        File.WriteAllText(filePath, json);
    }

    private static AppData Normalize(AppData? data)
    {
        if (data == null)
        {
            return Services.InitialData.Create();
        }

        data.Words ??= new List<Word>();
        data.Statistics ??= new Statistics();
        return data;
    }
}
