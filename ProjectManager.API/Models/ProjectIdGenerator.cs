public static class IdGenerator
{
    private static int _taskId = 0;
    private static int _memberId = 0;
    private static int _resourceId = 0;

    public static int NextTaskId() => Interlocked.Increment(ref _taskId);
    public static int NextMemberId() => Interlocked.Increment(ref _memberId);
    public static int NextResourceId() => Interlocked.Increment(ref _resourceId);
}