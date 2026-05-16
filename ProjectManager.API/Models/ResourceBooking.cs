using System.ComponentModel.DataAnnotations;

namespace ProjectManager.API.Models;

public class ResourceBooking
{
    [Key]
    public int Id { get; set; }
    public int TaskId { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
}