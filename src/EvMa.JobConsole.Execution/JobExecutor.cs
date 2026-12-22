using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Diagnostics;
using EvMa.JobConsole.Execution.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EvMa.JobConsole.Execution;

public sealed class JobExecutor : IJobExecutor
{
    public JobExecutor(
        JobExecutorOptions? options = null,
        IServiceScopeFactory? scopeFactory = null,
        ILogger<JobExecutor>? logger = null) =>
        throw new NotImplementedException();

    public Guid Id => throw new NotImplementedException();

    public Task Completion => throw new NotImplementedException();

    public Task<JobAdmissionResult<JobOperationHandle>> SubmitAsync(
        JobOperation operation,
        CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public Task<JobAdmissionResult<JobOperationHandle<T>>> SubmitAsync<T>(
        JobOperation<T> operation,
        CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public Task<JobAdmissionResult<ImmutableArray<JobOperationHandleBase>>> SubmitAsync(
        IEnumerable<JobOperationBase> operations,
        CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public JobAdmissionResult<JobGroupHandle> CreateGroup(JobGroupOptions? options = null) =>
        throw new NotImplementedException();

    public Task<JobAdmissionResult<JobGroupAdmission>> CreateGroupAsync(
        IEnumerable<JobOperationBase> operations,
        JobGroupOptions? options = null,
        CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public JobCommandResult Cancel(Guid operationId) =>
        throw new NotImplementedException();

    public JobCommandResult Cancel(JobOperationHandleBase handle) =>
        throw new NotImplementedException();

    public JobCommandResult CancelGroup(Guid groupId) =>
        throw new NotImplementedException();

    public JobCommandResult CancelGroup(JobGroupHandle handle) =>
        throw new NotImplementedException();

    public JobCommandResult CloseGroup(Guid groupId) =>
        throw new NotImplementedException();

    public JobCommandResult CloseGroup(JobGroupHandle handle) =>
        throw new NotImplementedException();

    public JobCommandResult PauseGroup(Guid groupId) =>
        throw new NotImplementedException();

    public JobCommandResult PauseGroup(JobGroupHandle handle) =>
        throw new NotImplementedException();

    public JobCommandResult ResumeGroup(Guid groupId) =>
        throw new NotImplementedException();

    public JobCommandResult ResumeGroup(JobGroupHandle handle) =>
        throw new NotImplementedException();

    public JobCommandResult SetPriority(Guid operationId, int priority) =>
        throw new NotImplementedException();

    public JobCommandResult SetPriority(JobOperationHandleBase handle, int priority) =>
        throw new NotImplementedException();

    public JobCommandResult Pause() =>
        throw new NotImplementedException();

    public JobCommandResult Resume() =>
        throw new NotImplementedException();

    public JobCommandResult CloseAdmission() =>
        throw new NotImplementedException();

    public JobCommandResult OpenAdmission() =>
        throw new NotImplementedException();

    public JobCommandResult SetMaxConcurrency(int? limit) =>
        throw new NotImplementedException();

    public JobCommandResult SetCategoryMaxConcurrency(string category, int? limit) =>
        throw new NotImplementedException();

    public JobCommandResult SetResourceCapacity(string resource, long capacity) =>
        throw new NotImplementedException();

    public JobClearQueueResult ClearQueue() =>
        throw new NotImplementedException();

    public JobCommandResult Stop(JobShutdownPolicy policy) =>
        throw new NotImplementedException();

    public JobCommandResult ReevaluateResourcePolicy() =>
        throw new NotImplementedException();

    public Task WaitForIdleAsync(CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public JobExecutorSnapshot GetSnapshot() =>
        throw new NotImplementedException();

    public bool TryGetOperationSnapshot(Guid id, [NotNullWhen(true)] out JobOperationSnapshot? snapshot) =>
        throw new NotImplementedException();

    public bool TryGetGroupSnapshot(Guid id, [NotNullWhen(true)] out JobGroupSnapshot? snapshot) =>
        throw new NotImplementedException();

    public bool TryGetResourceSnapshot(string name, [NotNullWhen(true)] out JobResourceSnapshot? snapshot) =>
        throw new NotImplementedException();

    public bool TryGetCategorySnapshot(string? name, [NotNullWhen(true)] out JobCategorySnapshot? snapshot) =>
        throw new NotImplementedException();

    public ImmutableArray<JobResourceSnapshot> GetResourceSnapshots() =>
        throw new NotImplementedException();

    public ImmutableArray<JobCategorySnapshot> GetCategorySnapshots() =>
        throw new NotImplementedException();

    public IAsyncEnumerable<JobNotification> SubscribeAsync(
        JobSubscriptionMode mode = JobSubscriptionMode.ChangesOnly,
        int? bufferCapacity = null,
        CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public ValueTask DisposeAsync() =>
        throw new NotImplementedException();
}
