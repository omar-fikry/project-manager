using Microsoft.AspNetCore.Mvc;
using ProjectManager.API.Models;
using ProjectManager.API.Services;

namespace ProjectManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResourcesController : ControllerBase
{
    private readonly ResourceService _service;

    public ResourcesController(ResourceService service)
    {
        _service = service;
    }

    // GET: api/resources
    [HttpGet]
    public async Task<ActionResult<List<Resource>>> GetAll()
    {
        var resources = await _service.GetAllAsync();
        return Ok(resources);
    }

    // GET: api/resources/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Resource>> GetById(int id)
    {
        var resource = await _service.GetByIdAsync(id);
        if (resource == null)
            return NotFound();
        return Ok(resource);
    }

    // POST: api/resources
    [HttpPost]
    public async Task<ActionResult<Resource>> Create(Resource resource)
    {
        var created = await _service.CreateAsync(resource);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/resources/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Resource resource)
    {
        if (id != resource.Id)
            return BadRequest("ID mismatch");

        await _service.UpdateAsync(resource);
        return NoContent();
    }

    // DELETE: api/resources/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    // GET: api/resources/5/availability?start=2024-01-01&end=2024-01-31
    [HttpGet("{id}/availability")]
    public async Task<ActionResult<bool>> CheckAvailability(
        int id, [FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        var isAvailable = await _service.IsAvailableAsync(id, start, end);
        return Ok(isAvailable);
    }
}