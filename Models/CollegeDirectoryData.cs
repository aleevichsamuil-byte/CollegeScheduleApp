namespace ScheduleApp.Models;

/// <summary>
/// Модель данных справочника групп и аудиторий для JSON-сериализации
/// </summary>
public class CollegeDirectoryData
{
    public List<string> ValidGroups { get; set; } = new();
    public Dictionary<int, List<string>> RoomSubjects { get; set; } = new();
}
