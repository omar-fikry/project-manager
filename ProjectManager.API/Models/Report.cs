using System.Text;

namespace ProjectManager.API.Models;

public abstract class Report
{
    public abstract string GenerateHeader();
    public abstract string GenerateBody();

    public string Print()
    {
        return GenerateHeader() + "\n" + GenerateBody();
    }
}

public class TaskReport : Report
{
    private readonly Project _project;

    public TaskReport(Project project)
    {
        _project = project;
    }

    public override string GenerateHeader() =>
        $"Project: {_project.Name} - Task Summary Report\n{new string('-', 40)}";

    public override string GenerateBody()
    {
        var sb = new StringBuilder();
        foreach (var task in _project.Tasks)
        {
            sb.AppendLine(task.ToString());
            if (task.Assignments.Any())
                sb.AppendLine($"  Assignees: {string.Join(", ", task.Assignments.Select(a => a.Member.Name))}");
            else
                sb.AppendLine("  No members assigned.");
        }
        return sb.ToString();
    }
}