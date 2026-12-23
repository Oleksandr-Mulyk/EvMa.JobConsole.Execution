using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobInitialSnapshot : JobNotification
{
    public long SequenceWatermark { get; init; }

    public required JobExecutorSnapshot Executor { get; init; }

    public ImmutableArray<JobOperationSnapshot> Operations { get; init; } = ImmutableArray<JobOperationSnapshot>.Empty;

    public ImmutableArray<JobGroupSnapshot> Groups { get; init; } = ImmutableArray<JobGroupSnapshot>.Empty;

    public ImmutableArray<JobResourceSnapshot> Resources { get; init; } = ImmutableArray<JobResourceSnapshot>.Empty;

    public ImmutableArray<JobCategorySnapshot> Categories { get; init; } = ImmutableArray<JobCategorySnapshot>.Empty;
}
