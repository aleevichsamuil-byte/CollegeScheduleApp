using ScheduleApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// --- ТЕСТОВАЯ ПРОВЕРКА ООП-МОДЕЛИ (Этап 1) ---
var testSchedule = new List<ScheduleItem>
{
    new ScheduleItem(DayOfWeekShort.Пн, 1, "26 хэв", LessonType.Theoretical, "Математика", 108),
    new ScheduleItem(DayOfWeekShort.Пн, 2, "63 тр", LessonType.Theoretical, "Устройство и экспл. автомобилей", 201),
    new ScheduleItem(DayOfWeekShort.Вт, 1, "47 ту", LessonType.Production, "ПО"),
    new ScheduleItem(DayOfWeekShort.Ср, 3, "43 шт", LessonType.Theoretical, "Информатика", 202)
};

foreach (var item in testSchedule)
{
    Console.WriteLine(item.ToString());
}
// ----------------------------------------------

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
