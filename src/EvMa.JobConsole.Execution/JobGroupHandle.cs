using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution;

public sealed class JobGroupHandle
{
    internal JobGroupHandle() =>
        throw new NotImplementedException();

    public Guid ExecutorId => throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public JobGroupSnapshot Snapshot => throw new NotImplementedException();

    public Task Completion => throw new NotImplementedException();
}
