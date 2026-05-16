using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;

namespace ProjectManager.API.Services;

public class TaskService
{
    private readonly AppDbContext _context;
    public TaskService(AppDbContext context) => _context = context;

    public async Task<List<AppTask>> GetAllAsync() => await _context.Tasks.Include(t => t.Assignments).ThenInclude(a => a.Member).Include(t => t.Assignments).ThenInclude(a => a.Resource).ToListAsync();

    public async Task<AppTask?> GetByIdAsync(int id) => await _context.Tasks.Include(t => t.Assignments).ThenInclude(a => a.Member).Include(t => t.Assignments).ThenInclude(a => a.Resource).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<AppTask> CreateAsync(AppTask task)
    {
        // Validate deadline >= project start (if project exists)
        if (task.ProjectId != 0)
        {
            var project = await _context.Projects.FindAsync(task.ProjectId);
            if (project != null && task.Deadline < project.StartDate)
                throw new InvalidOperationException("Task deadline cannot be earlier than project start date.");
        }

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task UpdateStatusAsync(int taskId, string newStatus)
    {
        var task = await _context.Tasks.FindAsync(taskId);
        if (task == null) throw new KeyNotFoundException();
        task.UpdateStatus(newStatus);
        await _context.SaveChangesAsync();
    }

    public async Task<Assignment> AssignMemberAsync(int taskId, int memberId, int resourceId, DateTime start, DateTime end)
    {
        var task = await _context.Tasks.Include(t => t.Assignments).FirstOrDefaultAsync(t => t.Id == taskId);
        if (task == null) throw new KeyNotFoundException("Task not found.");
        if (task.Status == "Completed")
            throw new TaskLockedException("Cannot assign to a completed task.");

        var resource = await _context.Resources.Include(r => r.Bookings).FirstOrDefaultAsync(r => r.Id == resourceId);
        if (resource == null) throw new KeyNotFoundException("Resource not found.");

        var member = await _context.TeamMembers.FindAsync(memberId);
        if (member == null) throw new KeyNotFoundException("Member not found.");

        // Business rule: resource availability check
resource.Book(task.Id, start, end);
        var assignment = new Assignment
        {
            TaskId = taskId,
            TeamMemberId = memberId,
            ResourceId = resourceId,
            StartDate = start,
            EndDate = end
        };

        _context.Assignments.Add(assignment);
        await _context.SaveChangesAsync();

        return assignment;
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}