using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;

namespace ProjectManager.API.Services;

public class MemberService
{
    private readonly AppDbContext _context;

    public MemberService(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<TeamMember>> GetAllAsync()
    {
        return await _context.TeamMembers
            .Include(m => m.AssignedTasks)
                .ThenInclude(a => a.Task)
            .ToListAsync();
    }

    // GET BY ID
    public async Task<TeamMember?> GetByIdAsync(int id)
    {
        return await _context.TeamMembers
            .Include(m => m.AssignedTasks)
                .ThenInclude(a => a.Task)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    // CREATE
    public async Task<TeamMember> CreateAsync(TeamMember member)
    {
        _context.TeamMembers.Add(member);
        await _context.SaveChangesAsync();
        return member;
    }

    // UPDATE
    public async Task UpdateAsync(TeamMember member)
    {
        _context.Entry(member).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    // DELETE
    public async Task DeleteAsync(int id)
    {
        var member = await _context.TeamMembers.FindAsync(id);
        if (member != null)
        {
            _context.TeamMembers.Remove(member);
            await _context.SaveChangesAsync();
        }
    }

    // GET MEMBER'S TASKS (bonus method - useful for the frontend)
    public async Task<List<AppTask>> GetMemberTasksAsync(int memberId)
    {
        var member = await _context.TeamMembers
            .Include(m => m.AssignedTasks)
                .ThenInclude(a => a.Task)
            .FirstOrDefaultAsync(m => m.Id == memberId);

        if (member == null)
            return new List<AppTask>();

        return member.AssignedTasks
            .Select(a => a.Task)
            .ToList();
    }
}