using Microsoft.AspNetCore.Mvc;
using ProjectManager.API.Models;
using ProjectManager.API.Services;

namespace ProjectManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly MemberService _service;

    public MembersController(MemberService service)
    {
        _service = service;
    }

    // GET: api/members
    [HttpGet]
    public async Task<ActionResult<List<TeamMember>>> GetAll()
    {
        var members = await _service.GetAllAsync();
        return Ok(members);
    }

    // GET: api/members/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TeamMember>> GetById(int id)
    {
        var member = await _service.GetByIdAsync(id);
        if (member == null)
            return NotFound();
        return Ok(member);
    }

    // POST: api/members
    [HttpPost]
    public async Task<ActionResult<TeamMember>> Create(TeamMember member)
    {
        var created = await _service.CreateAsync(member);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT: api/members/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TeamMember member)
    {
        if (id != member.Id)
            return BadRequest("ID mismatch");

        await _service.UpdateAsync(member);
        return NoContent();
    }

    // DELETE: api/members/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    // GET: api/members/5/tasks
    [HttpGet("{id}/tasks")]
    public async Task<ActionResult<List<AppTask>>> GetMemberTasks(int id)
    {
        var tasks = await _service.GetMemberTasksAsync(id);
        return Ok(tasks);
    }
}