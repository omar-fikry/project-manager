using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;

namespace ProjectManager.API.Services;

public class ProjectService
{
    private readonly AppDbContext _context;
    public ProjectService(AppDbContext context) => _context = context;

    public async Task<List<Project>> GetAllAsync() => await _context.Projects.Include(p => p.Tasks).ToListAsync();
    public async Task<Project?> GetByIdAsync(int id) => await _context.Projects.Include(p => p.Tasks).FirstOrDefaultAsync(p => p.Id == id);
    public async Task<Project> CreateAsync(Project project) { _context.Projects.Add(project); await _context.SaveChangesAsync(); return project; }
    public async Task UpdateAsync(Project project) { _context.Entry(project).State = EntityState.Modified; await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var p = await _context.Projects.FindAsync(id); if (p != null) { _context.Projects.Remove(p); await _context.SaveChangesAsync(); } }
}