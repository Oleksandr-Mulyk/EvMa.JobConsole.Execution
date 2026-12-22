namespace EvMa.JobConsole.Execution.Notifications;

public abstract record JobStateChangeNotification : JobNotification
{
    public long SequenceNumber { get; init; }

    public long StateVersion { get; init; }

    public DateTimeOffset OccurredAt { get; init; }
}
