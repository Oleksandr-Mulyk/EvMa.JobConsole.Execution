using System.Collections.Immutable;

namespace EvMa.JobConsole.Execution;

public sealed record JobDependencyOutcome
{
    public Guid OperationId { get; init; }

    public JobOperationState State { get; init; }

    public required ImmutableHashSet<JobOperationState> AcceptedStates { get; init; }
}
