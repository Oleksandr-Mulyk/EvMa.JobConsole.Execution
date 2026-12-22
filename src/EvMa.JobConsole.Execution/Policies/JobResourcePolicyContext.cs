using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Policies;

public sealed record JobResourcePolicyContext
{
    public required JobExecutorSnapshot Executor { get; init; }

    public required JobSelectionCandidate Candidate { get; init; }

    public ImmutableArray<JobResourceSnapshot> Resources { get; init; } = ImmutableArray<JobResourceSnapshot>.Empty;

    public ImmutableArray<JobResourceRequirement> ExistingReservations { get; init; } =
        ImmutableArray<JobResourceRequirement>.Empty;
}
