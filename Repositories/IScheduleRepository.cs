using ScheduleApp.Models;

namespace ScheduleApp.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с хранилищем расписания
/// </summary>
public interface IScheduleRepository
{
    List<ScheduleItem> GetAll();
    ScheduleItem? GetById(Guid id);
    void Add(ScheduleItem item);
    bool Update(ScheduleItem item);
    bool Delete(Guid id);
}
