using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Notifications;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class ConsumerWorkflow
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 2,
            Resources = [new JobResourceOptions { Name = "import-store", Capacity = 1 }],
        });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var notifications = executor.SubscribeAsync(JobSubscriptionMode.SnapshotAndChanges,
            cancellationToken: timeout.Token).GetAsyncEnumerator();
        if (await notifications.MoveNextAsync() && notifications.Current is JobInitialSnapshot initial)
        {
            Console.WriteLine($"Import starting at version {initial.Executor.StateVersion}");
        }

        Output.Command(executor.Pause());
        var read = Output.Accepted(await executor.SubmitAsync(
            JobOperation<string[]>.Create(() => ["A-104,3", "B-221,5"])));
        var validate = JobOperation<int>.Create(context =>
        {
            if (!context.TryGetDependencyResult(read, out var rows))
            {
                throw new InvalidOperationException("The read step did not provide rows.");
            }

            return rows.Count(row => row.Contains(',', StringComparison.Ordinal));
        }, new() { Dependencies = [new JobDependency(read)] });
        var valid = Output.Accepted(await executor.SubmitAsync(validate));

        var commit = JobOperation<int>.Create(context =>
        {
            if (context.AttemptNumber == 1)
            {
                throw new IOException("The import store is temporarily unavailable.");
            }

            return context.TryGetDependencyResult(valid, out var count)
                ? count
                : throw new InvalidOperationException("Validation count missing.");
        }, new()
        {
            Dependencies = [new JobDependency(valid)],
            Resources = [new JobResourceRequirement("import-store", 1)],
            MutexKey = "inventory-import",
            Retry = new JobRetryOptions
            {
                MaxAttempts = 2,
                DelayMode = JobRetryDelayMode.Fixed,
                Delay = TimeSpan.FromMilliseconds(100),
            },
        });
        var receipt = Output.Accepted(await executor.SubmitAsync(commit));
        Output.Command(executor.Resume());

        while (await notifications.MoveNextAsync())
        {
            if (notifications.Current is JobRetryScheduledNotification retry &&
                retry.Operation.OperationId == receipt.Id)
            {
                Console.WriteLine($"Retry scheduled at {retry.Operation.NextRetryAt:O}");
                break;
            }
        }

        Console.WriteLine($"Imported rows: {await receipt.Completion.WaitAsync(timeout.Token)}");
        await executor.WaitForIdleAsync(timeout.Token);
    }
}
