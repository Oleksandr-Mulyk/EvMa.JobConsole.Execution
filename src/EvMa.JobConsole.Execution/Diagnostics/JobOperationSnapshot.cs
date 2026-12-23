using System.Collections.Immutable;

namespace EvMa.JobConsole.Execution.Diagnostics;

public sealed record JobOperationSnapshot
{
    public Guid ExecutorId { get; init; }

    public Guid OperationId { get; init; }

    public Guid? GroupId { get; init; }

    public Guid? ParentOperationId { get; init; }

    public JobOperationState State { get; init; }

    public int Priority { get; init; }

    public string? Category { get; init; }

    public int AttemptNumber { get; init; }

    public int MaxAttempts { get; init; }

    public bool IsCancellationRequested { get; init; }

    public JobTerminationReason? PrimaryReason { get; init; }

    public ImmutableArray<JobTerminationReason> AdditionalReasons { get; init; } =
        ImmutableArray<JobTerminationReason>.Empty;

    public ImmutableArray<JobWaitingDetail> WaitingReasons { get; init; } = ImmutableArray<JobWaitingDetail>.Empty;

    public DateTimeOffset AcceptedAt { get; init; }

    public DateTimeOffset? FirstStartedAt { get; init; }

    public DateTimeOffset? LastAttemptStartedAt { get; init; }

    public DateTimeOffset? CompletedAt { get; init; }

    public DateTimeOffset? NotBefore { get; init; }

    public DateTimeOffset? NextRetryAt { get; init; }

    public DateTimeOffset? StartDeadline { get; init; }

    public DateTimeOffset? OperationDeadline { get; init; }

    public long StateVersion { get; init; }

    public DateTimeOffset CapturedAt { get; init; }
}
