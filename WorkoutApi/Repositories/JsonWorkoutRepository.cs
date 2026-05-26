using System.Text.Json;
using System.Text.Json.Serialization;
using WorkoutApp.Models;

namespace WorkoutApp.Repositories;

public class JsonWorkoutRepository : IWorkoutRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonWorkoutRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<Workout>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Workout>();
        var json = await File.ReadAllTextAsync(_filePath);
        return string.IsNullOrWhiteSpace(json) 
            ? new List<Workout>() 
            : JsonSerializer.Deserialize<List<Workout>>(json, _options) ?? new();
    }

    public async Task<Workout?> GetByIdAsync(Guid id)
    {
        var all = await GetAllAsync();
        return all.FirstOrDefault(x => x.Id == id);
    }

    public async Task AddAsync(Workout workout)
    {
        var all = await GetAllAsync();
        all.Add(workout);
        await SaveAllAsync(all);
    }

    public async Task UpdateAsync(Workout workout)
    {
        var all = await GetAllAsync();
        var index = all.FindIndex(x => x.Id == workout.Id);
        if (index >= 0)
        {
            all[index] = workout;
            await SaveAllAsync(all);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await GetAllAsync();
        all.RemoveAll(x => x.Id == id);
        await SaveAllAsync(all);
    }

    private async Task SaveAllAsync(List<Workout> workouts)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(workouts, _options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}