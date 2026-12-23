namespace EvMa.JobConsole.Execution.Diagnostics;

public sealed record JobResourceSnapshot
{
    public Guid ExecutorId { get; init; }

    public required string Name { get; init; }

    public long Capacity { get; init; }

    public long Occupied { get; init; }

    public long Available => throw new NotImplementedException();

    public bool IsOvercommitted => throw new NotImplementedException();

    public long StateVersion { get; init; }

    public DateTimeOffset CapturedAt { get; init; }
}
