using Microsoft.AspNetCore.Mvc;
using WorkoutApp.Models;
using WorkoutApp.Services;

namespace WorkoutApp.Controllers;

[ApiController]
[Route("api/workouts")]
public class WorkoutsController : ControllerBase
{
    private readonly IWorkoutService _service;

    public WorkoutsController(IWorkoutService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Workout>>> GetAll()
    {
        var workouts = await _service.GetAllAsync();
        return Ok(workouts);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Workout>> GetById(Guid id)
    {
        var workout = await _service.GetByIdAsync(id);
        if (workout == null)
            return NotFound(new { message = "Тренировка не найдена" });
        return Ok(workout);
    }

    [HttpPost]
    public async Task<ActionResult<Workout>> Create(Workout workout)
    {
        try
        {
            var created = await _service.CreateAsync(workout);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Workout workout)
    {
        var updated = await _service.UpdateAsync(id, workout);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] WorkoutStatus status)
    {
        var changed = await _service.ChangeStatusAsync(id, status);
        if (!changed) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}