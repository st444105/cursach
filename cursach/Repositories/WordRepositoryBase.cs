using System.IO;
using System.Text.Json;
using cursach.Models;

namespace cursach.Repositories;

public abstract class WordRepositoryBase : IWordRepository
{
    private readonly string _filePath;

    protected WordRepositoryBase(string filePath)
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

            return LoadFrom(_filePath);
        }
        catch (IOException)
        {
            return Services.InitialData.Create();
        }
        catch (UnauthorizedAccessException)
        {
            return Services.InitialData.Create();
        }
        catch (InvalidDataException)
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
        CreateDirectory();
        Export(_filePath, data);
    }

    public abstract AppData LoadFrom(string filePath);

    public abstract void Export(string filePath, AppData data);

    protected void CreateDirectory()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    protected static AppData Normalize(AppData? data)
    {
        return AppDataNormalizer.Normalize(data);
    }
}
