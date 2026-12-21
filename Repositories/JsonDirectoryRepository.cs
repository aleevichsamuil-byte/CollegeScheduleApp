using System.Text.Encodings.Web;
using System.Text.Json;
using ScheduleApp.Models;

namespace ScheduleApp.Repositories;

/// <summary>
/// Репозиторий для чтения и сохранения справочника колледжа в JSON-файле
/// </summary>
public class JsonDirectoryRepository : IDirectoryRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly object _fileLock = new();

    public JsonDirectoryRepository(string filePath = "Data/directory.json")
    {
        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        EnsureStorageExists();
    }

    private void EnsureStorageExists()
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (!File.Exists(_filePath))
        {
            var emptyData = new CollegeDirectoryData();
            File.WriteAllText(_filePath, JsonSerializer.Serialize(emptyData, _jsonOptions));
        }
    }

    public CollegeDirectoryData GetDirectory()
    {
        lock (_fileLock)
        {
            EnsureStorageExists();
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new CollegeDirectoryData();
            }

            return JsonSerializer.Deserialize<CollegeDirectoryData>(json, _jsonOptions)
                   ?? new CollegeDirectoryData();
        }
    }

    public void SaveDirectory(CollegeDirectoryData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        lock (_fileLock)
        {
            EnsureStorageExists();
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
