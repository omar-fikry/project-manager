using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;

namespace ProjectManager.API.Services;

public class ResourceService
{
    private readonly AppDbContext _context;

    public ResourceService(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<Resource>> GetAllAsync()
    {
        return await _context.Resources
            .Include(r => r.Bookings)
            .ToListAsync();
    }

    // GET BY ID
    public async Task<Resource?> GetByIdAsync(int id)
    {
        return await _context.Resources
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    // CREATE
    public async Task<Resource> CreateAsync(Resource resource)
    {
        _context.Resources.Add(resource);
        await _context.SaveChangesAsync();
        return resource;
    }

    // UPDATE
    public async Task UpdateAsync(Resource resource)
    {
        _context.Entry(resource).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    // DELETE
    public async Task DeleteAsync(int id)
    {
        var resource = await _context.Resources.FindAsync(id);
        if (resource != null)
        {
            _context.Resources.Remove(resource);
            await _context.SaveChangesAsync();
        }
    }

    // CHECK AVAILABILITY (bonus method)
    public async Task<bool> IsAvailableAsync(int resourceId, DateTime start, DateTime end)
    {
        var resource = await _context.Resources
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == resourceId);

        if (resource == null)
            return false;

        // Check if any booking overlaps with the given time period
        bool hasConflict = resource.Bookings.Any(b => b.Start < end && start < b.End);
        return !hasConflict;
    }
}