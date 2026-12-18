namespace ScheduleApp.Models;

/// <summary>
/// Модель пункта в расписании занятий
/// </summary>
public class ScheduleItem
{
    private int _lessonNumber;
    private string _groupName = string.Empty;
    private string _subject = string.Empty;
    private int? _classroom;
    public Guid Id { get; set; } = Guid.NewGuid();
    public DayOfWeekShort DayOfWeek { get; set; }

    public int LessonNumber
    {
        get => _lessonNumber;
        set
        {
            if (value < 1 || value > 8)
                throw new ArgumentOutOfRangeException(nameof(LessonNumber), "Номер урока должен быть от 1 до 8.");
            _lessonNumber = value;
        }
    }

    public string GroupName
    {
        get => _groupName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название группы не может быть пустым.");
            _groupName = value.Trim();
        }
    }

    public LessonType Type { get; set; }

    public string Subject
    {
        get => Type == LessonType.Production ? "ПО" : _subject;
        set
        {
            if (Type == LessonType.Production)
            {
                _subject = "ПО";
                return;
            }
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название теоретического предмета не может быть пустым.");
            _subject = value.Trim();
        }
    }

    public int? Classroom
    {
        get => Type == LessonType.Production ? null : _classroom;
        set
        {
            if (Type == LessonType.Production)
            {
                _classroom = null;
                return;
            }
            if (!value.HasValue || !ClassroomDirectory.RoomSubjects.ContainsKey(value.Value))
                throw new ArgumentException($"Аудитория {value} не существует в главном корпусе.");

            _classroom = value;
        }
    }

    // Конструктор без параметров (необходим для будущей JSON-сериализации)
    public ScheduleItem() { }

    // Параметризованный конструктор для удобного создания объектов
    public ScheduleItem(DayOfWeekShort day, int lessonNumber, string groupName, LessonType type, string subject, int? classroom = null)
    {
        DayOfWeek = day;
        LessonNumber = lessonNumber;
        GroupName = groupName;
        Type = type;
        Subject = subject;
        Classroom = classroom;

        ValidateRoomSubjectMatch();
    }

    /// <summary>
    /// Проверяет соответствие теоретического предмета закрепленной аудитории
    /// </summary>
    public void ValidateRoomSubjectMatch()
    {
        if (Type == LessonType.Theoretical)
        {
            if (!Classroom.HasValue || !ClassroomDirectory.IsValidAssignment(Classroom.Value, Subject))
            {
                throw new InvalidOperationException(
                    $"Предмет «{Subject}» не закреплен за аудиторией №{Classroom}.");
            }
        }
    }

    /// <summary>
    /// Переопределение метода для форматированного вывода информации о занятии
    /// </summary>
    public override string ToString()
    {
        string location = Type == LessonType.Production
            ? "Мастерские"
            : $"ауд. {Classroom}";

        return $"[{DayOfWeek}, {LessonNumber} урок] Группа {GroupName}: {Subject} ({location})";
    }
}
