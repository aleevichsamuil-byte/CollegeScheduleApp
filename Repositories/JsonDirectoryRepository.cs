using ScheduleApp.Models;

namespace ScheduleApp.Repositories;

/// <summary>
/// Репозиторий для чтения и сохранения справочника колледжа в JSON-файле
/// </summary>
public class JsonDirectoryRepository : BaseJsonRepository<CollegeDirectoryData>, IDirectoryRepository
{
    public JsonDirectoryRepository(string filePath = "Data/directory.json")
        : base(filePath)
    {
    }

    public CollegeDirectoryData GetDirectory()
    {
        return ReadData();
    }

    public void SaveDirectory(CollegeDirectoryData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        WriteData(data);
    }
}
