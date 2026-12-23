namespace EvMa.JobConsole.Execution;

public sealed class JobExecutorIdentity
{
    public JobExecutorIdentity() =>
        throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public bool Owns(JobOperationHandleBase handle) =>
        throw new NotImplementedException();

    public bool Owns(JobGroupHandle handle) =>
        throw new NotImplementedException();
}
