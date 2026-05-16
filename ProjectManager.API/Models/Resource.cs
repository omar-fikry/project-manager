using System.ComponentModel.DataAnnotations;

namespace ProjectManager.API.Models;

public class Resource
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<ResourceBooking> Bookings { get; set; } = new();

    public Resource()
    {
        Id = IdGenerator.NextResourceId();
    }

    public void Book(int taskId, DateTime start, DateTime end)
    {
        if (Bookings.Any(b => b.Start < end && start < b.End))
            throw new ResourceConflictException($"Resource '{Name}' is already booked in that period.");

        Bookings.Add(new ResourceBooking
        {
            TaskId = taskId,
            Start = start,
            End = end
        });
    }
}