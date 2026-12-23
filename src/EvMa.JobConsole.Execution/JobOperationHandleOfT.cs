namespace EvMa.JobConsole.Execution;

public sealed class JobOperationHandle<T> : JobOperationHandleBase
{
    internal JobOperationHandle() =>
        throw new NotImplementedException();

    public new Task<T> Completion => throw new NotImplementedException();
}
