using EvMa.JobConsole.Execution.Configuration;

namespace EvMa.JobConsole.Execution;

public sealed class JobOperation<T> : JobOperationBase
{
    private JobOperation() =>
        throw new NotImplementedException();

    public static JobOperation<T> Create(Func<T> execute, JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public static JobOperation<T> CreateAsync(Func<Task<T>> execute, JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public static JobOperation<T> Create(Func<JobExecutionContext, T> execute, JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public static JobOperation<T> CreateAsync(
        Func<JobExecutionContext, Task<T>> execute,
        JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public Func<JobExecutionContext, Task<T>> Execute => throw new NotImplementedException();

    public override TResult Accept<TResult>(IJobOperationVisitor<TResult> visitor) =>
        throw new NotImplementedException();
}
