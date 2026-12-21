using ScheduleApp.Models;

namespace ScheduleApp.Repositories;

/// <summary>
/// Репозиторий для хранения расписания занятий в JSON-файле
/// </summary>
public class JsonScheduleRepository : BaseJsonRepository<List<ScheduleItem>>, IScheduleRepository
{
    public JsonScheduleRepository(string filePath = "Data/schedule.json")
        : base(filePath)
    {
    }

    public List<ScheduleItem> GetAll()
    {
        return ReadData();
    }

    public ScheduleItem? GetById(Guid id)
    {
        return ReadData().FirstOrDefault(x => x.Id == id);
    }

    public void Add(ScheduleItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var items = ReadData();
        items.Add(item);
        WriteData(items);
    }

    public bool Update(ScheduleItem updatedItem)
    {
        ArgumentNullException.ThrowIfNull(updatedItem);

        var items = ReadData();
        int index = items.FindIndex(x => x.Id == updatedItem.Id);

        if (index == -1)
        {
            return false;
        }

        items[index] = updatedItem;
        WriteData(items);
        return true;
    }

    public bool Delete(Guid id)
    {
        var items = ReadData();
        int removedCount = items.RemoveAll(x => x.Id == id);

        if (removedCount == 0)
        {
            return false;
        }

        WriteData(items);
        return true;
    }
}
