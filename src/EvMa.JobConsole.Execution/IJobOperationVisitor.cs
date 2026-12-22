namespace EvMa.JobConsole.Execution;

public interface IJobOperationVisitor<TResult>
{
    TResult Visit(JobOperation operation);

    TResult Visit<T>(JobOperation<T> operation);
}
