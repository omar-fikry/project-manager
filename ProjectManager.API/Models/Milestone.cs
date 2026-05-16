using System.ComponentModel.DataAnnotations;


namespace ProjectManager.API.Models;

public sealed class Milestone : IWorkItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    private string status = "Pending";
    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public void UpdateStatus(string newStatus) => status = newStatus;
    public int GetEstimatedHours() => 0;
    public override string ToString() => $"Milestone: {Title} [{status}]";
}