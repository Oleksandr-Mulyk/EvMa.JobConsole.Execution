namespace EvMa.JobConsole.Execution.Diagnostics;

public sealed record JobExecutorSnapshot
{
    public Guid ExecutorId { get; init; }

    public JobExecutorState State { get; init; }

    public bool IsAdmissionOpen { get; init; }

    public bool HasFatalFailure { get; init; }

    public bool IsPaused { get; init; }

    public JobShutdownPolicy? ShutdownPolicy { get; init; }

    public long PendingCount { get; init; }

    public long RunningCount { get; init; }

    public int AdmissionWaiterCount { get; init; }

    public int? MaxConcurrency { get; init; }

    public int? QueueCapacity { get; init; }

    public bool IsQueueEmpty => throw new NotImplementedException();

    public bool IsIdle => throw new NotImplementedException();

    public long StateVersion { get; init; }

    public DateTimeOffset CapturedAt { get; init; }
}
