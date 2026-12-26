using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class FailureAndRetries
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var exhausted = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
            () => throw new IOException("Persistent failure"), new() { Retry = new() { MaxAttempts = 2 } })));
        var independent = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(() => { })));
        try
        {
            await exhausted.Completion;
        }
        catch (IOException)
        {
            Console.WriteLine($"Failed after {exhausted.Snapshot.AttemptNumber} attempts");
        }

        await Output.TerminalAsync(independent);
        await CompareOwnershipAsync(JobResourceOwnership.Attempt);
        await CompareOwnershipAsync(JobResourceOwnership.Operation);
    }

    private static async Task CompareOwnershipAsync(JobResourceOwnership ownership)
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 2,
            Resources = [new JobResourceOptions { Name = "import", Capacity = 1 }],
        });
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fail = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var operation = JobOperation<string>.CreateAsync(async context =>
        {
            Console.WriteLine($"{ownership}: attempt {context.AttemptNumber}");
            if (context.AttemptNumber == 1)
            {
                entered.TrySetResult();
                await fail.Task.WaitAsync(context.CancellationToken);
                throw new IOException("Temporary import failure.");
            }

            return "Imported";
        }, new()
        {
            CancellationToken = limit.Token,
            Resources = [new JobResourceRequirement("import", 1)],
            ResourceOwnership = ownership,
            Retry = new JobRetryOptions
            {
                MaxAttempts = 2,
                DelayMode = JobRetryDelayMode.Fixed,
                Delay = TimeSpan.FromSeconds(2),
            },
        });

        try
        {
            var handle = Output.Accepted(await executor.SubmitAsync(operation, limit.Token));
            await entered.Task.WaitAsync(limit.Token);
            var competitor = Output.Accepted(await executor.SubmitAsync(
                JobOperation<Diagnostics.JobOperationSnapshot>.Create(() =>
            {
                var snapshot = handle.Snapshot;
                Console.WriteLine($"{ownership}: competitor acquired import while original was {snapshot.State}");
                return snapshot;
            }, new()
            {
                CancellationToken = limit.Token,
                Resources = [new JobResourceRequirement("import", 1)],
            }), limit.Token));

            fail.TrySetResult();
            // The competitor captures one snapshot when it acquires the same resource.
            // A missed backoff window is not evidence of incorrect resource ownership.
            var observed = await competitor.Completion.WaitAsync(limit.Token);
            var duringBackoff = observed.State == JobOperationState.Pending
                && observed.AttemptNumber == 1
                && observed.NextRetryAt is { } retryAt
                && retryAt > observed.CapturedAt;
            var afterRetry = observed.State == JobOperationState.Succeeded && observed.AttemptNumber == 2;

            if (ownership == JobResourceOwnership.Operation && duringBackoff)
            {
                throw new InvalidOperationException(
                    "The competitor acquired the operation-owned resource during backoff.");
            }

            if (ownership == JobResourceOwnership.Attempt && duringBackoff)
            {
                Console.WriteLine("Attempt ownership: competitor acquired the released resource during backoff.");
            }
            else if (ownership == JobResourceOwnership.Operation && afterRetry)
            {
                Console.WriteLine("Operation ownership: competitor acquired the resource after the successful retry.");
            }
            else
            {
                Console.WriteLine($"{ownership}: INCONCLUSIVE (acquisition outside the expected observation window).");
            }

            Console.WriteLine($"{handle.Id}: {await handle.Completion.WaitAsync(limit.Token)}");
        }
        finally
        {
            fail.TrySetResult();
            limit.Cancel();
        }
    }
}
