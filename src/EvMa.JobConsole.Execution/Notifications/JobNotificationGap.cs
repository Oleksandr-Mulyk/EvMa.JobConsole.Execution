namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobNotificationGap : JobNotification
{
    public long FirstLostSequenceNumber { get; init; }

    public long LastLostSequenceNumber { get; init; }

    public long LostCount { get; init; }
}
