using ScheduleApp.Models;

namespace ScheduleApp.Services;

/// <summary>
/// Инитерфейс сервиса бизнес-логики учета расписания занятий
/// </summary>
public interface IScheduleService
{
    List<ScheduleItem> GetSchedule(string? groupName = null, DayOfWeekShort? day = null);
    ScheduleItem? GetById(Guid id);
    ScheduleItem CreateLesson(ScheduleItem item);
    ScheduleItem UpdateLesson(Guid id, ScheduleItem updatedItem);
    bool DeleteLesson(Guid id);
}
