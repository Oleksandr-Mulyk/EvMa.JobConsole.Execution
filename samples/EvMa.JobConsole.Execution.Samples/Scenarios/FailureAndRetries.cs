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
            // Observe the retry window directly, even when the competitor must wait for completion.
            while (handle.Snapshot.NextRetryAt is null)
            {
                if (handle.Completion.IsCompleted)
                {
                    throw new InvalidOperationException("Missed the retry window.");
                }

                await Task.Delay(10, limit.Token);
            }

            if (ownership == JobResourceOwnership.Operation)
            {
                var resource = executor.GetResourceSnapshots().Single(item => item.Name == "import");
                Console.WriteLine($"Occupied during backoff: {resource.Occupied}");
                if (resource.Occupied != 1 || competitor.Snapshot.State != JobOperationState.Pending)
                {
                    throw new InvalidOperationException("Expected the original operation to retain the slot.");
                }
            }

            var observed = await competitor.Completion.WaitAsync(limit.Token);
            var expected = ownership == JobResourceOwnership.Attempt
                ? observed.AttemptNumber == 1 && observed.NextRetryAt > observed.CapturedAt
                : observed.State == JobOperationState.Succeeded && observed.AttemptNumber == 2;
            if (!expected)
            {
                throw new InvalidOperationException($"Unexpected acquisition order for {ownership}.");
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
