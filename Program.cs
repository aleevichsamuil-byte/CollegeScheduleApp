using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using ScheduleApp.Models;
using ScheduleApp.Repositories;
using ScheduleApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Настройка контроллеров и JSON-сериализации для REST API
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Встроенная генерация спецификации OpenAPI (.NET 10)
builder.Services.AddOpenApi();

// Регистрация слоев архитектуры (DI)
builder.Services.AddSingleton<IScheduleRepository, JsonScheduleRepository>();
builder.Services.AddSingleton<IDirectoryRepository, JsonDirectoryRepository>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();

var app = builder.Build();

// Включаем OpenAPI JSON и интерактивный интерфейс Swagger UI
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "CollegeScheduleApp API v1");
});

// Инициализация начальных данных при первом запуске, если schedule.json пуст
using (var scope = app.Services.CreateScope())
{
    var scheduleService = scope.ServiceProvider.GetRequiredService<IScheduleService>();
    if (scheduleService.GetSchedule().Count == 0)
    {
        scheduleService.CreateLesson(new ScheduleItem(DayOfWeekShort.Пн, 1, "26 хэв", LessonType.Theoretical, "Математика", 108));
        scheduleService.CreateLesson(new ScheduleItem(DayOfWeekShort.Пн, 2, "63 тр", LessonType.Theoretical, "Устройство и экспл. автомобилей", 201));
        scheduleService.CreateLesson(new ScheduleItem(DayOfWeekShort.Вт, 1, "47 ту", LessonType.Production, "ПО"));
        scheduleService.CreateLesson(new ScheduleItem(DayOfWeekShort.Ср, 3, "43 шт", LessonType.Theoretical, "Информатика", 202));
    }
}

app.UseHttpsRedirection();

// Включаем раздачу веб-интерфейса (wwwroot/index.html)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

app.Run();
