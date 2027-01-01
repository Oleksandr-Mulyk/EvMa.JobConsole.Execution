using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Diagnostics;
using EvMa.JobConsole.Execution.Notifications;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class AlternativeExecutor
{
    internal static async Task RunAsync()
    {
        await using IJobExecutor executor = new StandaloneExecutor();
        using var admission = new CancellationTokenSource();
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            var notice = Output.Accepted(await executor.SubmitAsync(JobOperation.CreateAsync(
                context => gate.Task.WaitAsync(context.CancellationToken)),
                admission.Token).WaitAsync(TimeSpan.FromSeconds(5)));
            admission.Cancel();
            Console.WriteLine($"Still incomplete after admission: {!notice.Completion.IsCompleted}");
            gate.TrySetResult();
            await notice.Completion;
        }
        finally
        {
            gate.TrySetResult();
        }
        var result = Output.Accepted(await executor.SubmitAsync(JobOperation<int>.Create(() => 42)));
        Console.WriteLine($"Executor owns {result.Id}: {result.ExecutorId == executor.Id}");
        Console.WriteLine($"Typed result: {await result.Completion}");
    }

    // This adapter only runs standalone submissions on the thread pool. It has no queue or scheduling policy.
    private sealed class StandaloneExecutor : IJobExecutor
    {
        private readonly JobExecutorIdentity identity = new();
        private readonly TaskCompletionSource stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Guid Id => identity.Id;

        public Task Completion => stopped.Task;

        public async Task<JobAdmissionResult<JobOperationHandle>> SubmitAsync(
            JobOperation operation,
            CancellationToken cancellationToken = default) =>
            await SubmitCoreAsync<JobOperationHandle>(operation, cancellationToken);

        public async Task<JobAdmissionResult<JobOperationHandle<T>>> SubmitAsync<T>(
            JobOperation<T> operation,
            CancellationToken cancellationToken = default) =>
            await SubmitCoreAsync<JobOperationHandle<T>>(operation, cancellationToken);

        public Task<JobAdmissionResult<ImmutableArray<JobOperationHandleBase>>> SubmitAsync(
            IEnumerable<JobOperationBase> operations,
            CancellationToken cancellationToken = default) => throw Unsupported();

        public ValueTask DisposeAsync()
        {
            stopped.TrySetResult();
            return ValueTask.CompletedTask;
        }

        private async Task<JobAdmissionResult<THandle>> SubmitCoreAsync<THandle>(
            JobOperationBase operation,
            CancellationToken token) where THandle : JobOperationHandleBase
        {
            ObjectDisposedException.ThrowIf(Completion.IsCompleted, this);
            if (token.IsCancellationRequested)
            {
                return JobAdmissionResult<THandle>.Canceled();
            }

            var options = operation.Options;
            var retry = options.Retry;
            var hooks = options.Hooks;
            if (options.CancellationToken.CanBeCanceled ||
                options.GetType() != typeof(JobOperationOptions) || options.Id != null ||
                options.GroupId != null || options.Priority != 0 || options.Category != null ||
                options.DuplicateKey != null || options.MutexKey != null || options.Resources.Any() ||
                options.Dependencies.Any() || options.DependencyMode != default ||
                options.UnsatisfiedDependencyPolicy != default || options.ResourceOwnership != default ||
                options.NotBefore != null || options.StartDeadline != null || options.OperationDeadline != null ||
                options.QueueTimeout != null || options.AttemptTimeout != null || options.TaskScheduler != null ||
                options.ContextFlow != null || retry.MaxAttempts != 1 || retry.Policy != null ||
                retry.DelayMode != default || retry.Delay != default || retry.MaxDelay != TimeSpan.MaxValue ||
                retry.Jitter != default || retry.RetryTimeouts || retry.RetryCleanupFailures ||
                retry.RetryHookFailures || hooks.BeforeExecution.Any() || hooks.AfterSuccess.Any() ||
                hooks.AfterFailure.Any() || hooks.AfterTimeout.Any() || hooks.AfterCancellation.Any())
            {
                throw Unsupported();
            }

            if (token.IsCancellationRequested)
            {
                return JobAdmissionResult<THandle>.Canceled();
            }

            var handle = await operation.Accept(new StandaloneVisitor(identity));
            return JobAdmissionResult<THandle>.Accepted((THandle)handle);
        }

        private static NotSupportedException Unsupported() =>
            new("Only single submissions with default options and optional admission cancellation are supported.");

        public JobAdmissionResult<JobGroupHandle> CreateGroup(JobGroupOptions? options = null) =>
            throw Unsupported();

        public Task<JobAdmissionResult<JobGroupAdmission>> CreateGroupAsync(
            IEnumerable<JobOperationBase> operations,
            JobGroupOptions? options = null,
            CancellationToken cancellationToken = default) =>
            throw Unsupported();

        public JobCommandResult Cancel(Guid operationId) =>
            throw Unsupported();

        public JobCommandResult Cancel(JobOperationHandleBase handle) =>
            throw Unsupported();

        public JobCommandResult CancelGroup(Guid groupId) =>
            throw Unsupported();

        public JobCommandResult CancelGroup(JobGroupHandle handle) =>
            throw Unsupported();

        public JobCommandResult CloseGroup(Guid groupId) =>
            throw Unsupported();

        public JobCommandResult CloseGroup(JobGroupHandle handle) =>
            throw Unsupported();

        public JobCommandResult PauseGroup(Guid groupId) =>
            throw Unsupported();

        public JobCommandResult PauseGroup(JobGroupHandle handle) =>
            throw Unsupported();

        public JobCommandResult ResumeGroup(Guid groupId) =>
            throw Unsupported();

        public JobCommandResult ResumeGroup(JobGroupHandle handle) =>
            throw Unsupported();

        public JobCommandResult SetPriority(Guid operationId, int priority) =>
            throw Unsupported();

        public JobCommandResult SetPriority(JobOperationHandleBase handle, int priority) =>
            throw Unsupported();

        public JobCommandResult Pause() =>
            throw Unsupported();

        public JobCommandResult Resume() =>
            throw Unsupported();

        public JobCommandResult CloseAdmission() =>
            throw Unsupported();

        public JobCommandResult OpenAdmission() =>
            throw Unsupported();

        public JobCommandResult SetMaxConcurrency(int? limit) =>
            throw Unsupported();

        public JobCommandResult SetCategoryMaxConcurrency(string category, int? limit) =>
            throw Unsupported();

        public JobCommandResult SetResourceCapacity(string resource, long capacity) =>
            throw Unsupported();

        public JobClearQueueResult ClearQueue() =>
            throw Unsupported();

        public JobCommandResult Stop(JobShutdownPolicy policy) =>
            throw Unsupported();

        public JobCommandResult ReevaluateResourcePolicy() =>
            throw Unsupported();

        public Task WaitForIdleAsync(CancellationToken cancellationToken = default) =>
            throw Unsupported();

        public JobExecutorSnapshot GetSnapshot() =>
            throw Unsupported();

        public bool TryGetOperationSnapshot(Guid id, [NotNullWhen(true)] out JobOperationSnapshot? snapshot) =>
            throw Unsupported();

        public bool TryGetGroupSnapshot(Guid id, [NotNullWhen(true)] out JobGroupSnapshot? snapshot) =>
            throw Unsupported();

        public bool TryGetResourceSnapshot(string name, [NotNullWhen(true)] out JobResourceSnapshot? snapshot) =>
            throw Unsupported();

        public bool TryGetCategorySnapshot(string? name, [NotNullWhen(true)] out JobCategorySnapshot? snapshot) =>
            throw Unsupported();

        public ImmutableArray<JobResourceSnapshot> GetResourceSnapshots() =>
            throw Unsupported();

        public ImmutableArray<JobCategorySnapshot> GetCategorySnapshots() =>
            throw Unsupported();

        public IAsyncEnumerable<JobNotification> SubscribeAsync(
            JobSubscriptionMode mode = JobSubscriptionMode.ChangesOnly,
            int? bufferCapacity = null,
            CancellationToken cancellationToken = default) =>
            throw Unsupported();
    }

    private sealed class StandaloneVisitor(JobExecutorIdentity identity)
        : IJobOperationVisitor<Task<JobOperationHandleBase>>
    {
        public Task<JobOperationHandleBase> Visit(JobOperation operation)
        {
            var initial = CreateSnapshot();
            var source = new JobOperationHandleSource(identity, initial);
            _ = Task.Run(() => ExecuteAsync(
                initial,
                snapshot => source.TryUpdateSnapshot(snapshot),
                operation.Execute,
                snapshot => source.TrySetResult(snapshot),
                (snapshot, exception) => source.TrySetException(snapshot, exception)));
            return Task.FromResult<JobOperationHandleBase>(source.Handle);
        }

        public Task<JobOperationHandleBase> Visit<T>(JobOperation<T> operation)
        {
            var initial = CreateSnapshot();
            var source = new JobOperationHandleSource<T>(identity, initial);
            T? result = default;
            _ = Task.Run(() => ExecuteAsync(
                initial,
                snapshot => source.TryUpdateSnapshot(snapshot),
                async context => result = await operation.Execute(context),
                snapshot => source.TrySetResult(snapshot, result!),
                (snapshot, exception) => source.TrySetException(snapshot, exception)));
            return Task.FromResult<JobOperationHandleBase>(source.Handle);
        }

        private JobOperationSnapshot CreateSnapshot()
        {
            var now = TimeProvider.System.GetUtcNow();
            return new JobOperationSnapshot
            {
                ExecutorId = identity.Id,
                OperationId = Guid.NewGuid(),
                State = JobOperationState.Pending,
                MaxAttempts = 1,
                AcceptedAt = now,
                CapturedAt = now,
            };
        }

        private async Task ExecuteAsync(
            JobOperationSnapshot initial,
            Action<JobOperationSnapshot> publish,
            Func<JobExecutionContext, Task> execute,
            Action<JobOperationSnapshot> succeed,
            Action<JobOperationSnapshot, Exception> fault)
        {
            var start = TimeProvider.System.GetUtcNow();
            initial = initial with
            {
                State = JobOperationState.Running,
                AttemptNumber = 1,
                StateVersion = 1,
                FirstStartedAt = start,
                LastAttemptStartedAt = start,
                CapturedAt = start,
            };
            publish(initial);
            var context = new StandaloneContext(identity.Id, initial.OperationId);
            try
            {
                await execute(context);
            }
            catch (Exception exception)
            {
                fault(Finish(JobOperationState.Faulted), exception);
                return;
            }

            succeed(Finish(JobOperationState.Succeeded));

            JobOperationSnapshot Finish(JobOperationState state)
            {
                var now = TimeProvider.System.GetUtcNow();
                return initial with { State = state, CompletedAt = now, CapturedAt = now, StateVersion = 2 };
            }
        }
    }

    private sealed class StandaloneContext(Guid executorId, Guid operationId)
        : JobExecutionContext
    {
        public override Guid ExecutorId => executorId;

        public override Guid OperationId => operationId;

        public override Guid? GroupId => null;

        public override int AttemptNumber => 1;

        public override CancellationToken CancellationToken => CancellationToken.None;

        public override TimeProvider TimeProvider => TimeProvider.System;

        public override IServiceProvider? Services => null;

        public override bool TryGetDependencyResult<T>(
            JobOperationHandle<T> dependency,
            [MaybeNullWhen(false)] out T result) =>
            TryGetDependencyResult(dependency.Id, out result);

        public override bool TryGetDependencyResult<T>(Guid dependencyId, [MaybeNullWhen(false)] out T result)
        {
            result = default;
            return false;
        }

        public override Task<JobAdmissionResult<JobOperationHandle>> SubmitChildAsync(
            JobOperation operation,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public override Task<JobAdmissionResult<JobOperationHandle<T>>> SubmitChildAsync<T>(
            JobOperation<T> operation,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public override Task<JobAdmissionResult<JobOperationHandle>> TryStartChildAsync(
            JobOperation operation,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public override Task<JobAdmissionResult<JobOperationHandle<T>>> TryStartChildAsync<T>(
            JobOperation<T> operation,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
