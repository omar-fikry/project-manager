using Microsoft.AspNetCore.Mvc;
using ProjectManager.API.Services;

namespace ProjectManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _service;

    public ReportsController(ReportService service)
    {
        _service = service;
    }

    // GET: api/reports/task/5
    [HttpGet("task/{projectId}")]
    public async Task<IActionResult> GetTaskReport(int projectId)
    {
        var report = await _service.GetTaskReportAsync(projectId);
        return Ok(new { report });
    }

    // GET: api/reports/resources
    [HttpGet("resources")]
    public async Task<IActionResult> GetResourceReport()
    {
        var report = await _service.GetResourceReportAsync();
        return Ok(new { report });
    }
}