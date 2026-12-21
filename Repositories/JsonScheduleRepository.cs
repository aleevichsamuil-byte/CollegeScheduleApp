using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ScheduleApp.Models;

namespace ScheduleApp.Repositories;

/// <summary>
/// Репозиторий для хранения расписания занятий в JSON-файле
/// </summary>
public class JsonScheduleRepository : IScheduleRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly object _fileLock = new();

    public JsonScheduleRepository(string filePath = "Data/schedule.json")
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
            File.WriteAllText(_filePath, "[]");
        }
    }

    private List<ScheduleItem> ReadFromFile()
    {
        lock (_fileLock)
        {
            EnsureStorageExists();
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<ScheduleItem>();
            }

            return JsonSerializer.Deserialize<List<ScheduleItem>>(json, _jsonOptions)
                   ?? new List<ScheduleItem>();
        }
    }

    private void WriteToFile(List<ScheduleItem> items)
    {
        lock (_fileLock)
        {
            EnsureStorageExists();
            string json = JsonSerializer.Serialize(items, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }

    public List<ScheduleItem> GetAll()
    {
        return ReadFromFile();
    }

    public ScheduleItem? GetById(Guid id)
    {
        return ReadFromFile().FirstOrDefault(x => x.Id == id);
    }

    public void Add(ScheduleItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var items = ReadFromFile();
        items.Add(item);
        WriteToFile(items);
    }

    public bool Update(ScheduleItem updatedItem)
    {
        ArgumentNullException.ThrowIfNull(updatedItem);

        var items = ReadFromFile();
        int index = items.FindIndex(x => x.Id == updatedItem.Id);

        if (index == -1)
        {
            return false;
        }

        items[index] = updatedItem;
        WriteToFile(items);
        return true;
    }

    public bool Delete(Guid id)
    {
        var items = ReadFromFile();
        int removedCount = items.RemoveAll(x => x.Id == id);

        if (removedCount == 0)
        {
            return false;
        }

        WriteToFile(items);
        return true;
    }
}
