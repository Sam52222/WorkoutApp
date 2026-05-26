using WorkoutApp.Repositories;
using WorkoutApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers();

// Добавляем Swagger (теперь пакет установлен)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Путь к JSON-файлу
var dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "workouts.json");
builder.Services.AddSingleton<IWorkoutRepository>(new JsonWorkoutRepository(dataPath));
builder.Services.AddScoped<IWorkoutService, WorkoutService>();

// CORS для разработки (всё в одной строке без лишних точек)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();