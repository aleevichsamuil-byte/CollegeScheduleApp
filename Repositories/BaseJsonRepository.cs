using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScheduleApp.Repositories;

/// <summary>
/// Базовый абстрактный репозиторий для потокобезопасной работы с JSON-файлами
/// </summary>
public abstract class BaseJsonRepository<T> where T : new()
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly object _fileLock = new();

    protected BaseJsonRepository(string filePath)
    {
        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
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
            WriteData(new T());
        }
    }

    protected T ReadData()
    {
        lock (_fileLock)
        {
            EnsureStorageExists();
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new T();
            }

            return JsonSerializer.Deserialize<T>(json, _jsonOptions) ?? new T();
        }
    }

    protected void WriteData(T data)
    {
        lock (_fileLock)
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
