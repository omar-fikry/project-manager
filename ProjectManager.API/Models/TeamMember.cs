using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProjectManager.API.Models;

public class TeamMember
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    
    [JsonIgnore]
    public List<Assignment> AssignedTasks { get; set; } = new();

    public TeamMember()
    {
        Id = IdGenerator.NextMemberId();
    }

    public override string ToString() => $"{Name} ({Role})";
}