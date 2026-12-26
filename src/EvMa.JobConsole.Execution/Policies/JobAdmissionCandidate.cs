using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Configuration;

namespace EvMa.JobConsole.Execution.Policies;

public sealed record JobAdmissionCandidate
{
    public Guid OperationId { get; init; }

    public Guid? GroupId { get; init; }

    public string? Category { get; init; }

    public int Priority { get; init; }

    public ImmutableArray<JobResourceRequirement> Resources { get; init; } =
        ImmutableArray<JobResourceRequirement>.Empty;
}
