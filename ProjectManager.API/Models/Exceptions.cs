namespace ProjectManager.API.Models;

public class ResourceConflictException : Exception
{
    public ResourceConflictException(string message) : base(message) { }
}

public class TaskLockedException : Exception
{
    public TaskLockedException(string message) : base(message) { }
}