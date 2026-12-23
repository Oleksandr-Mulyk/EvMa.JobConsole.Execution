using EvMa.JobConsole.Execution.Configuration;

namespace EvMa.JobConsole.Execution;

public sealed class JobOperation : JobOperationBase
{
    private JobOperation() =>
        throw new NotImplementedException();

    public static JobOperation Create(Action execute, JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public static JobOperation CreateAsync(Func<Task> execute, JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public static JobOperation Create(Action<JobExecutionContext> execute, JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public static JobOperation CreateAsync(
        Func<JobExecutionContext, Task> execute,
        JobOperationOptions? options = null) =>
        throw new NotImplementedException();

    public Func<JobExecutionContext, Task> Execute => throw new NotImplementedException();

    public override TResult Accept<TResult>(IJobOperationVisitor<TResult> visitor) =>
        throw new NotImplementedException();
}
