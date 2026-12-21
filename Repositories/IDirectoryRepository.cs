using ScheduleApp.Models;

namespace ScheduleApp.Repositories;

/// <summary>
/// Интерфейс репозитория для работы со справочником групп и аудиторий
/// </summary>
public interface IDirectoryRepository
{
    CollegeDirectoryData GetDirectory();
    void SaveDirectory(CollegeDirectoryData data);
}
