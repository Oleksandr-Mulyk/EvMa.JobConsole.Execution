using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution;

public abstract class JobOperationHandleBase
{
    private protected JobOperationHandleBase() =>
        throw new NotImplementedException();

    public Guid ExecutorId => throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public JobOperationSnapshot Snapshot => throw new NotImplementedException();

    public Task Completion => throw new NotImplementedException();
}
