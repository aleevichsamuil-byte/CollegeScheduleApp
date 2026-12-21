using Microsoft.AspNetCore.Mvc;
using ScheduleApp.Models;
using ScheduleApp.Repositories;
using ScheduleApp.Services;

namespace ScheduleApp.Controllers;

/// <summary>
/// REST API контроллер для управления расписанием занятий Ивьевского государственного колледжа
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ScheduleController : ControllerBase
{
    private readonly IScheduleService _scheduleService;
    private readonly IDirectoryRepository _directoryRepository;

    public ScheduleController(IScheduleService scheduleService, IDirectoryRepository directoryRepository)
    {
        _scheduleService = scheduleService;
        _directoryRepository = directoryRepository;
    }

    /// <summary>
    /// Получить всё расписание (с опциональной фильтрацией по группе и дню недели)
    /// </summary>
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? group = null, [FromQuery] DayOfWeekShort? day = null)
    {
        var items = _scheduleService.GetSchedule(group, day);
        return Ok(items);
    }

    /// <summary>
    /// Получить один пункт расписания по идентификатору
    /// </summary>
    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var item = _scheduleService.GetById(id);
        if (item is null)
        {
            return NotFound(new { error = $"Занятие с ID {id} не найдено." });
        }

        return Ok(item);
    }

    /// <summary>
    /// Добавить новый пункт в расписание
    /// </summary>
    [HttpPost]
    public IActionResult Create([FromBody] ScheduleItem item)
    {
        try
        {
            var created = _scheduleService.CreateLesson(item);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Полностью обновить пункт расписания
    /// </summary>
    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] ScheduleItem updatedItem)
    {
        try
        {
            var result = _scheduleService.UpdateLesson(id, updatedItem);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Оперативная замена в расписании (меняет тип занятия, предмет и аудиторию для выбранной пары)
    /// </summary>
    [HttpPut("{id:guid}/replace")]
    public IActionResult Replace(Guid id, [FromBody] ReplaceLessonDto dto)
    {
        var existing = _scheduleService.GetById(id);
        if (existing is null)
        {
            return NotFound(new { error = $"Занятие с ID {id} не найдено." });
        }

        try
        {
            var replacement = new ScheduleItem
            {
                Id = existing.Id,
                DayOfWeek = existing.DayOfWeek,
                LessonNumber = existing.LessonNumber,
                GroupName = existing.GroupName,
                Type = dto.Type,
                Subject = dto.Subject,
                Classroom = dto.Classroom
            };

            var result = _scheduleService.UpdateLesson(id, replacement);
            return Ok(result);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Удалить пункт из расписания
    /// </summary>
    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        bool deleted = _scheduleService.DeleteLesson(id);
        if (!deleted)
        {
            return NotFound(new { error = $"Занятие с ID {id} не найдено." });
        }

        return NoContent();
    }

    /// <summary>
    /// Вспомогательный маршрут: получить справочник групп и аудиторий из Data/directory.json
    /// </summary>
    [HttpGet("directory")]
    public IActionResult GetDirectory()
    {
        var directory = _directoryRepository.GetDirectory();
        return Ok(directory);
    }
}

/// <summary>
/// DTO-модель для запроса оперативной замены занятия
/// </summary>
public class ReplaceLessonDto
{
    public LessonType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public int? Classroom { get; set; }
}
