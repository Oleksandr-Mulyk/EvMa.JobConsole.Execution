using System.Collections.Immutable;

namespace EvMa.JobConsole.Execution.Configuration;

public sealed class JobDependency
{
    public JobDependency(Guid operationId, IEnumerable<JobOperationState>? acceptedStates = null) =>
        throw new NotImplementedException();

    public JobDependency(JobOperationHandleBase operation, IEnumerable<JobOperationState>? acceptedStates = null) =>
        throw new NotImplementedException();

    public Guid OperationId => throw new NotImplementedException();

    public JobOperationHandleBase? Handle => throw new NotImplementedException();

    public ImmutableHashSet<JobOperationState> AcceptedStates => throw new NotImplementedException();
}
