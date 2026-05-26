using WorkoutApp.Models;

namespace WorkoutApp.Services;

public interface IWorkoutService
{
    Task<List<Workout>> GetAllAsync();
    Task<Workout?> GetByIdAsync(Guid id);
    Task<Workout> CreateAsync(Workout workout);
    Task<bool> UpdateAsync(Guid id, Workout workout);
    Task<bool> DeleteAsync(Guid id);
    Task<bool> ChangeStatusAsync(Guid id, WorkoutStatus newStatus);
}