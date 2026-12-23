using System.Collections.Immutable;
using EvMa.JobConsole.Execution.Configuration;

namespace EvMa.JobConsole.Execution;

public class DependencyNotSatisfiedException : Exception
{
    public DependencyNotSatisfiedException(
        Guid operationId,
        JobDependencyMode mode,
        ImmutableArray<JobDependencyOutcome> outcomes) =>
        throw new NotImplementedException();

    public Guid OperationId => throw new NotImplementedException();

    public JobDependencyMode Mode => throw new NotImplementedException();

    public ImmutableArray<JobDependencyOutcome> Outcomes => throw new NotImplementedException();
}
