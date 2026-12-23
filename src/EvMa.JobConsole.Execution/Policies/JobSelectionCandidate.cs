using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Configuration;

namespace EvMa.JobConsole.Execution.Policies;

public sealed record JobSelectionCandidate
{
    public Guid OperationId { get; init; }

    public Guid? GroupId { get; init; }

    public string? Category { get; init; }

    public int Priority { get; init; }

    public long EffectivePriority { get; init; }

    public TimeSpan WaitingTime { get; init; }

    public long AdmissionOrder { get; init; }

    public int NextAttemptNumber { get; init; }

    public ImmutableArray<JobResourceRequirement> Resources { get; init; } =
        ImmutableArray<JobResourceRequirement>.Empty;
}
