using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProjectManager.API.Models;

public class AppTask : IWorkItem
{
    [Key]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; private set; } = "Open";
    public int EstimatedHours { get; set; }
    public DateTime Deadline { get; set; }
    public int ProjectId { get; set; }
    
    [JsonIgnore]
    public Project? Project { get; set; }
    
    public List<Assignment> Assignments { get; set; } = new();

    public AppTask()
    {
        Id = IdGenerator.NextTaskId();
    }

    public void UpdateStatus(string newStatus)
    {
        if (Status == "Completed")
            throw new TaskLockedException("Cannot change status of a completed task.");
        Status = newStatus;
    }

    public int GetEstimatedHours() => EstimatedHours;

    public override string ToString() => $"Task: {Title} [{Status}] - {EstimatedHours}h";
}