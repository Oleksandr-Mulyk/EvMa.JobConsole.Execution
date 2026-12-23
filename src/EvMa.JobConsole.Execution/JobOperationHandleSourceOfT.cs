using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution;

public sealed class JobOperationHandleSource<T>
{
    public JobOperationHandleSource(JobExecutorIdentity identity, JobOperationSnapshot initialSnapshot) =>
        throw new NotImplementedException();

    public JobOperationHandle<T> Handle => throw new NotImplementedException();

    public bool TryUpdateSnapshot(JobOperationSnapshot snapshot) =>
        throw new NotImplementedException();

    public bool TrySetResult(JobOperationSnapshot snapshot, T result) =>
        throw new NotImplementedException();

    public bool TrySetException(JobOperationSnapshot snapshot, Exception exception) =>
        throw new NotImplementedException();

    public bool TrySetCanceled(JobOperationSnapshot snapshot, CancellationToken token) =>
        throw new NotImplementedException();

    public bool TrySetTimedOut(JobOperationSnapshot snapshot, TimeoutException exception) =>
        throw new NotImplementedException();

    public bool TrySetSkipped(JobOperationSnapshot snapshot, DependencyNotSatisfiedException exception) =>
        throw new NotImplementedException();
}
