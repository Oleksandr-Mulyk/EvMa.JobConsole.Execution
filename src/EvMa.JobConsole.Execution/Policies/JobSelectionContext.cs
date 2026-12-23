using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Policies;

public sealed record JobSelectionContext
{
    public required JobExecutorSnapshot Executor { get; init; }

    public required ImmutableArray<JobSelectionCandidate> Candidates { get; init; } =
        ImmutableArray<JobSelectionCandidate>.Empty;
}
