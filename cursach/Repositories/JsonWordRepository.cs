using System.IO;
using System.Text;
using System.Text.Json;
using cursach.Models;

namespace cursach.Repositories;

public class JsonWordRepository : WordRepositoryBase
{
    public JsonWordRepository()
        : base(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FrenchTrainer", "appdata.json"))
    {
    }

    public JsonWordRepository(string filePath)
        : base(filePath)
    {
    }

    public override AppData LoadFrom(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<AppData>(json);
        if (data == null || data.Words == null)
        {
            throw new InvalidDataException("Некорректный формат JSON.");
        }
        return Normalize(data);
    }

    public override void Export(string filePath, AppData data)
    {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json, new UTF8Encoding(false));
    }
}
