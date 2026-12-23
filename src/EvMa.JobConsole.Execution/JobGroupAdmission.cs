using System.Collections.Immutable;

namespace EvMa.JobConsole.Execution;

public sealed class JobGroupAdmission
{
    public JobGroupAdmission(JobGroupHandle group, ImmutableArray<JobOperationHandleBase> operations) =>
        throw new NotImplementedException();

    public JobGroupHandle Group => throw new NotImplementedException();

    public ImmutableArray<JobOperationHandleBase> Operations => throw new NotImplementedException();
}
