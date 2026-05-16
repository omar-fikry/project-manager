using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProjectManager.API.Models;

public class Project
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    
    [JsonIgnore]
    public List<AppTask> Tasks { get; set; } = new();
}