using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution;

public sealed class JobGroupHandleSource
{
    public JobGroupHandleSource(JobExecutorIdentity identity, JobGroupSnapshot initialSnapshot) =>
        throw new NotImplementedException();

    public JobGroupHandle Handle => throw new NotImplementedException();

    public bool TryUpdateSnapshot(JobGroupSnapshot snapshot) =>
        throw new NotImplementedException();

    public bool TrySetCompleted(JobGroupSnapshot snapshot) =>
        throw new NotImplementedException();
}
