using WorkoutApp.Models;
using WorkoutApp.Repositories;

namespace WorkoutApp.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IWorkoutRepository _repository;
    public WorkoutService(IWorkoutRepository repository) => _repository = repository;

    public Task<List<Workout>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Workout?> GetByIdAsync(Guid id) => _repository.GetByIdAsync(id);

    public async Task<Workout> CreateAsync(Workout workout)
    {
        if (string.IsNullOrWhiteSpace(workout.Name))
            throw new ArgumentException("Название тренировки обязательно.");
        if (workout.ScheduledDate < DateTime.Now.Date)
            throw new ArgumentException("Дата тренировки не может быть в прошлом.");
        await _repository.AddAsync(workout);
        return workout;
    }

    public async Task<bool> UpdateAsync(Guid id, Workout workout)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        workout.Id = id;
        await _repository.UpdateAsync(workout);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, WorkoutStatus newStatus)
    {
        var workout = await _repository.GetByIdAsync(id);
        if (workout == null) return false;
        workout.ChangeStatus(newStatus);
        await _repository.UpdateAsync(workout);
        return true;
    }
}