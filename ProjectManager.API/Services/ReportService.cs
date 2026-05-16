using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;
using System.Text;

namespace ProjectManager.API.Services;

public class ReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    // GENERATE TASK REPORT FOR A PROJECT
    public async Task<string> GetTaskReportAsync(int projectId)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
                .ThenInclude(t => t.Assignments)
                    .ThenInclude(a => a.Member)
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project == null)
            return "Project not found.";

        var report = new TaskReport(project);
        return report.Print();
    }

    // GENERATE RESOURCE USAGE REPORT (extra feature)
    public async Task<string> GetResourceReportAsync()
    {
        var resources = await _context.Resources
            .Include(r => r.Bookings)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("RESOURCE USAGE REPORT");
        sb.AppendLine(new string('-', 40));

        foreach (var resource in resources)
        {
            sb.AppendLine($"Resource: {resource.Name}");
            sb.AppendLine($"  Total Bookings: {resource.Bookings.Count}");

            if (resource.Bookings.Any())
            {
                foreach (var booking in resource.Bookings)
                {
                    sb.AppendLine($"  - Booked from {booking.Start:yyyy-MM-dd} to {booking.End:yyyy-MM-dd}");
                }
            }
            else
            {
                sb.AppendLine("  No bookings.");
            }
            sb.AppendLine();
        }

        return sb.ToString();
    }
}