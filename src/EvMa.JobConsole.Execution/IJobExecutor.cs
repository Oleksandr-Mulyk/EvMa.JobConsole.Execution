using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Diagnostics;
using EvMa.JobConsole.Execution.Notifications;

namespace EvMa.JobConsole.Execution;

public interface IJobExecutor : IAsyncDisposable
{
    Guid Id { get; }

    Task Completion { get; }

    Task<JobAdmissionResult<JobOperationHandle>> SubmitAsync(
        JobOperation operation,
        CancellationToken cancellationToken = default);

    Task<JobAdmissionResult<JobOperationHandle<T>>> SubmitAsync<T>(
        JobOperation<T> operation,
        CancellationToken cancellationToken = default);

    Task<JobAdmissionResult<ImmutableArray<JobOperationHandleBase>>> SubmitAsync(
        IEnumerable<JobOperationBase> operations,
        CancellationToken cancellationToken = default);

    JobAdmissionResult<JobGroupHandle> CreateGroup(JobGroupOptions? options = null);

    Task<JobAdmissionResult<JobGroupAdmission>> CreateGroupAsync(
        IEnumerable<JobOperationBase> operations,
        JobGroupOptions? options = null,
        CancellationToken cancellationToken = default);

    JobCommandResult Cancel(Guid operationId);

    JobCommandResult Cancel(JobOperationHandleBase handle);

    JobCommandResult CancelGroup(Guid groupId);

    JobCommandResult CancelGroup(JobGroupHandle handle);

    JobCommandResult CloseGroup(Guid groupId);

    JobCommandResult CloseGroup(JobGroupHandle handle);

    JobCommandResult PauseGroup(Guid groupId);

    JobCommandResult PauseGroup(JobGroupHandle handle);

    JobCommandResult ResumeGroup(Guid groupId);

    JobCommandResult ResumeGroup(JobGroupHandle handle);

    JobCommandResult SetPriority(Guid operationId, int priority);

    JobCommandResult SetPriority(JobOperationHandleBase handle, int priority);

    JobCommandResult Pause();

    JobCommandResult Resume();

    JobCommandResult CloseAdmission();

    JobCommandResult OpenAdmission();

    JobCommandResult SetMaxConcurrency(int? limit);

    JobCommandResult SetCategoryMaxConcurrency(string category, int? limit);

    JobCommandResult SetResourceCapacity(string resource, long capacity);

    JobClearQueueResult ClearQueue();

    JobCommandResult Stop(JobShutdownPolicy policy);

    JobCommandResult ReevaluateResourcePolicy();

    Task WaitForIdleAsync(CancellationToken cancellationToken = default);

    JobExecutorSnapshot GetSnapshot();

    bool TryGetOperationSnapshot(Guid id, [NotNullWhen(true)] out JobOperationSnapshot? snapshot);

    bool TryGetGroupSnapshot(Guid id, [NotNullWhen(true)] out JobGroupSnapshot? snapshot);

    bool TryGetResourceSnapshot(string name, [NotNullWhen(true)] out JobResourceSnapshot? snapshot);

    bool TryGetCategorySnapshot(string? name, [NotNullWhen(true)] out JobCategorySnapshot? snapshot);

    ImmutableArray<JobResourceSnapshot> GetResourceSnapshots();

    ImmutableArray<JobCategorySnapshot> GetCategorySnapshots();

    IAsyncEnumerable<JobNotification> SubscribeAsync(
        JobSubscriptionMode mode = JobSubscriptionMode.ChangesOnly,
        int? bufferCapacity = null,
        CancellationToken cancellationToken = default);
}
