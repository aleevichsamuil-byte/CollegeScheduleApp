using ScheduleApp.Repositories;

namespace ScheduleApp.Models;

/// <summary>
/// Справочник соответствия аудиторий главного корпуса и учебных предметов (загружается из JSON)
/// </summary>
public static class ClassroomDirectory
{
    private static readonly IDirectoryRepository _repository = new JsonDirectoryRepository();
    private static CollegeDirectoryData _cachedData = _repository.GetDirectory();

    public static List<string> ValidGroups => _cachedData.ValidGroups;

    public static Dictionary<int, List<string>> RoomSubjects => _cachedData.RoomSubjects;

    /// <summary>
    /// Перезагружает справочник из файла Data/directory.json
    /// </summary>
    public static void Reload()
    {
        _cachedData = _repository.GetDirectory();
    }

    public static bool IsValidAssignment(int room, string subject)
    {
        return RoomSubjects.TryGetValue(room, out var subjects) &&
               subjects.Any(s => s.Equals(subject.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
