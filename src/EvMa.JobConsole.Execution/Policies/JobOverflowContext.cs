using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Policies;

public sealed record JobOverflowContext
{
    public required JobExecutorSnapshot Executor { get; init; }

    public int RequestedCount => throw new NotImplementedException();

    public ImmutableArray<JobAdmissionCandidate> Operations { get; init; } =
        ImmutableArray<JobAdmissionCandidate>.Empty;
}
