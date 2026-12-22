using EvMa.JobConsole.Execution.Configuration;

namespace EvMa.JobConsole.Execution;

public abstract class JobOperationBase
{
    private protected JobOperationBase() =>
        throw new NotImplementedException();

    public JobOperationOptions Options => throw new NotImplementedException();

    public abstract TResult Accept<TResult>(IJobOperationVisitor<TResult> visitor);
}
