namespace EvMa.JobConsole.Execution.Diagnostics;

public sealed record JobCategorySnapshot
{
    public Guid ExecutorId { get; init; }

    public string? Name { get; init; }

    public int? MaxConcurrency { get; init; }

    public long PendingCount { get; init; }

    public long RunningCount { get; init; }

    public long? AvailableSlots => throw new NotImplementedException();

    public bool IsOvercommitted => throw new NotImplementedException();

    public long StateVersion { get; init; }

    public DateTimeOffset CapturedAt { get; init; }
}
