using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProjectManager.API.Models;

public class Assignment
{
    [Key]
    public int Id { get; set; }
    public int TaskId { get; set; }
    
    [JsonIgnore]
    public AppTask Task { get; set; } = null!;
    
    public int TeamMemberId { get; set; }
    public TeamMember Member { get; set; } = null!;
    
    public int ResourceId { get; set; }
    public Resource Resource { get; set; } = null!;
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}