using System.Diagnostics.CodeAnalysis;

namespace EvMa.JobConsole.Execution;

public abstract class JobExecutionContext
{
    protected JobExecutionContext() =>
        throw new NotImplementedException();

    public abstract Guid ExecutorId { get; }

    public abstract Guid OperationId { get; }

    public abstract Guid? GroupId { get; }

    public abstract int AttemptNumber { get; }

    public abstract CancellationToken CancellationToken { get; }

    public abstract TimeProvider TimeProvider { get; }

    public abstract IServiceProvider? Services { get; }

    public abstract bool TryGetDependencyResult<T>(
        JobOperationHandle<T> dependency,
        [MaybeNullWhen(false)] out T result);

    public abstract bool TryGetDependencyResult<T>(Guid dependencyId, [MaybeNullWhen(false)] out T result);

    public abstract Task<JobAdmissionResult<JobOperationHandle>> SubmitChildAsync(
        JobOperation operation,
        CancellationToken cancellationToken = default);

    public abstract Task<JobAdmissionResult<JobOperationHandle<T>>> SubmitChildAsync<T>(
        JobOperation<T> operation,
        CancellationToken cancellationToken = default);

    public abstract Task<JobAdmissionResult<JobOperationHandle>> TryStartChildAsync(
        JobOperation operation,
        CancellationToken cancellationToken = default);

    public abstract Task<JobAdmissionResult<JobOperationHandle<T>>> TryStartChildAsync<T>(
        JobOperation<T> operation,
        CancellationToken cancellationToken = default);
}
