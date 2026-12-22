namespace EvMa.JobConsole.Execution.Diagnostics;

public sealed record JobGroupSnapshot
{
    public Guid ExecutorId { get; init; }

    public Guid GroupId { get; init; }

    public JobGroupState State { get; init; }

    public bool IsPaused { get; init; }

    public bool IsCancellationRequested { get; init; }

    public long AcceptedCount { get; init; }

    public long PendingCount { get; init; }

    public long RunningCount { get; init; }

    public long SucceededCount { get; init; }

    public long FaultedCount { get; init; }

    public long CanceledCount { get; init; }

    public long TimedOutCount { get; init; }

    public long SkippedCount { get; init; }

    public long CompletedCount => throw new NotImplementedException();

    public long UnfinishedCount => throw new NotImplementedException();

    public long StateVersion { get; init; }

    public DateTimeOffset CapturedAt { get; init; }
}
