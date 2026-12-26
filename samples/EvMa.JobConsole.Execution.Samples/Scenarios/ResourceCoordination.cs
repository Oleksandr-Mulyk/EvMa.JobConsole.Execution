using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class ResourceCoordination
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 2,
            Resources =
            [
                new JobResourceOptions { Name = "writer", Capacity = 1 },
                new JobResourceOptions { Name = "buffer", Capacity = 2 },
            ],
            Hooks = new JobLifecycleHooks
            {
                AfterSuccess = [(context, _) =>
                {
                    Console.WriteLine($"Cleanup for {context.OperationId}");
                    return Task.CompletedTask;
                }],
            },
        });
        foreach (var mutex in new[] { true, false })
        {
            var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var concurrent = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            JobOperation Write(int part) => JobOperation.CreateAsync(async context =>
            {
                Console.WriteLine($"Mutex={mutex}, part {part} started");
                if (!entered.TrySetResult())
                {
                    concurrent.TrySetResult();
                }
                await release.Task.WaitAsync(TimeSpan.FromSeconds(5), context.CancellationToken);
            }, new()
            {
                Resources = mutex ? [] : [new JobResourceRequirement("writer", 1),
                    new JobResourceRequirement("buffer", 1)],
                MutexKey = mutex ? "inventory.csv" : null,
                ResourceOwnership = JobResourceOwnership.Operation,
            });

            try
            {
                var first = Output.Accepted(await executor.SubmitAsync(Write(1)));
                await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
                var second = Output.Accepted(await executor.SubmitAsync(Write(2)));
                Console.WriteLine($"Blocked by: {string.Join(", ", second.Snapshot.WaitingReasons)}");
                if (!mutex)
                {
                    Output.Command(executor.SetResourceCapacity("writer", 2));
                    await concurrent.Task.WaitAsync(TimeSpan.FromSeconds(5));
                }

                release.TrySetResult();
                await Task.WhenAll(first.Completion, second.Completion);
            }
            finally
            {
                release.TrySetResult();
            }
        }
    }
}
