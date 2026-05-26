using System;

namespace WorkoutApp.Models;

public class Workout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime ScheduledDate { get; set; } = DateTime.Now.AddDays(1);
    public WorkoutStatus Status { get; private set; } = WorkoutStatus.Planned;
    public string Intensity { get; set; } = "Medium";

    public void ChangeStatus(WorkoutStatus newStatus)
    {
        Status = newStatus;
    }
}