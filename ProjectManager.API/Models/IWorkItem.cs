public interface IWorkItem
{
    void UpdateStatus(string newStatus);
    int GetEstimatedHours();
}