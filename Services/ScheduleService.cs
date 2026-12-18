using ScheduleApp.Models;
using ScheduleApp.Repositories;

namespace ScheduleApp.Services;

/// <summary>
/// Сервис управления расписанием занятий Ивьевского государственного колледжа
/// </summary>
public class ScheduleService : IScheduleService
{
    private readonly IScheduleRepository _repository;

    public ScheduleService(IScheduleRepository repository)
    {
        _repository = repository;
    }

    public List<ScheduleItem> GetSchedule(string? groupName = null, DayOfWeekShort? day = null)
    {
        var items = _repository.GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(groupName))
        {
            items = items.Where(x => x.GroupName.Equals(groupName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (day.HasValue)
        {
            items = items.Where(x => x.DayOfWeek == day.Value);
        }

        return items
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.LessonNumber)
            .ThenBy(x => x.GroupName)
            .ToList();
    }

    public ScheduleItem? GetById(Guid id) => _repository.GetById(id);

    public ScheduleItem CreateLesson(ScheduleItem item)
    {
        ValidateBusinessRules(item, ignoreId: null);
        item.Id = Guid.NewGuid();
        _repository.Add(item);
        return item;
    }

    public ScheduleItem UpdateLesson(Guid id, ScheduleItem updatedItem)
    {
        var existing = _repository.GetById(id)
            ?? throw new KeyNotFoundException($"Занятие с ID {id} не найдено.");

        updatedItem.Id = existing.Id;
        ValidateBusinessRules(updatedItem, ignoreId: id);

        _repository.Update(updatedItem);
        return updatedItem;
    }

    public bool DeleteLesson(Guid id) => _repository.Delete(id);

    private void ValidateBusinessRules(ScheduleItem item, Guid? ignoreId)
    {
        // 1. Проверка существования группы в колледже
        if (!ClassroomDirectory.ValidGroups.Any(g => g.Equals(item.GroupName, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Группа «{item.GroupName}» не найдена в справочнике колледжа.");
        }

        // 2. Проверка соответствия предмета и кабинета (для теории)
        item.ValidateRoomSubjectMatch();

        var allLessons = _repository.GetAll()
            .Where(x => !ignoreId.HasValue || x.Id != ignoreId.Value)
            .ToList();

        // 3. Проверка накладки для учебной группы
        bool groupBusy = allLessons.Any(x =>
            x.DayOfWeek == item.DayOfWeek &&
            x.LessonNumber == item.LessonNumber &&
            x.GroupName.Equals(item.GroupName, StringComparison.OrdinalIgnoreCase));

        if (groupBusy)
        {
            throw new InvalidOperationException(
                $"У группы {item.GroupName} уже стоит занятие в {item.DayOfWeek} на {item.LessonNumber}-м уроке.");
        }

        // 4. Проверка занятости аудитории (только для теоретического обучения)
        if (item.Type == LessonType.Theoretical && item.Classroom.HasValue)
        {
            bool roomBusy = allLessons.Any(x =>
                x.Type == LessonType.Theoretical &&
                x.DayOfWeek == item.DayOfWeek &&
                x.LessonNumber == item.LessonNumber &&
                x.Classroom == item.Classroom);

            if (roomBusy)
            {
                throw new InvalidOperationException(
                    $"Аудитория №{item.Classroom} уже занята в {item.DayOfWeek} на {item.LessonNumber}-м уроке.");
            }
        }
    }
}
