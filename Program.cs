using ScheduleApp.Models;
using ScheduleApp.Repositories;
using ScheduleApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Регистрация слоев приложения (Этап 2 и Этап 3)
builder.Services.AddSingleton<IScheduleRepository, JsonScheduleRepository>();
builder.Services.AddSingleton<IDirectoryRepository, JsonDirectoryRepository>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();

// --- ПРОВЕРКА JSON-ХРАНИЛИЩА (Этап 3) ---
var repository = new JsonScheduleRepository();
var service = new ScheduleService(repository);

if (service.GetSchedule().Count == 0)
{
    service.CreateLesson(new ScheduleItem(DayOfWeekShort.Пн, 1, "26 хэв", LessonType.Theoretical, "Математика", 108));
    service.CreateLesson(new ScheduleItem(DayOfWeekShort.Пн, 2, "63 тр", LessonType.Theoretical, "Устройство и экспл. автомобилей", 201));
    service.CreateLesson(new ScheduleItem(DayOfWeekShort.Вт, 1, "47 ту", LessonType.Production, "ПО"));
    service.CreateLesson(new ScheduleItem(DayOfWeekShort.Ср, 3, "43 шт", LessonType.Theoretical, "Информатика", 202));
    Console.WriteLine("Файл Data/schedule.json был пуст. Добавлены 4 тестовых занятия.");
}
else
{
    Console.WriteLine($"Данные успешно восстановлены из Data/schedule.json после перезапуска ({service.GetSchedule().Count} записей):");
    foreach (var item in service.GetSchedule())
    {
        Console.WriteLine(item.ToString());
    }
}
// -----------------------------------------

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
