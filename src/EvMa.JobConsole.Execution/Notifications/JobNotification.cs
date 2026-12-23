namespace EvMa.JobConsole.Execution.Notifications;

public abstract record JobNotification
{
    public Guid ExecutorId { get; init; }
}
