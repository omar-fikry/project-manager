using Microsoft.AspNetCore.Mvc;
using ProjectManager.API.Models;
using ProjectManager.API.Services;

namespace ProjectManager.API.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly TaskService _service;

    public TasksController(TaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AppTask>>> GetAll()
    {
        var tasks = await _service.GetAllAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppTask>> GetById(int id)
    {
        var task = await _service.GetByIdAsync(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<AppTask>> Create(AppTask task)
    {
        try
        {
            var created = await _service.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
    {
        try
        {
            await _service.UpdateStatusAsync(id, newStatus);
            return NoContent();
        }
        catch (TaskLockedException ex)
        {
            return Conflict(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/assignments")]
    public async Task<IActionResult> AssignMember(int id, [FromBody] AssignmentDto dto)
    {
        try
        {
            var assignment = await _service.AssignMemberAsync(
                id, dto.MemberId, dto.ResourceId, dto.Start, dto.End);
            return Ok(assignment);
        }
        catch (ResourceConflictException ex)
        {
            return Conflict(ex.Message);
        }
        catch (TaskLockedException ex)
        {
            return Conflict(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}

public class AssignmentDto
{
    public int MemberId { get; set; }
    public int ResourceId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}