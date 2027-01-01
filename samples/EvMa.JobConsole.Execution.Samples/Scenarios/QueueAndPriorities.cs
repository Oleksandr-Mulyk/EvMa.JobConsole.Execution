using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class QueueAndPriorities
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 1,
            QueueCapacity = 3,
            StarvationMode = JobStarvationMode.Aging,
            AgingInterval = TimeSpan.FromMilliseconds(100),
        });
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            var blocker = Output.Accepted(await executor.SubmitAsync(JobOperation.CreateAsync(async context =>
            {
                entered.TrySetResult();
                await release.Task.WaitAsync(context.CancellationToken);
            }, new() { CancellationToken = limit.Token }), limit.Token));
            await entered.Task.WaitAsync(limit.Token);

            var routine = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
                () => Console.WriteLine("Started routine"), new() { Priority = 1, CancellationToken = limit.Token }),
                limit.Token));
            Output.Command(executor.SetPriority(routine, 4));
            // Only the occupied slot prevents dispatch. Routine can age past priority 5.
            await Task.Delay(TimeSpan.FromMilliseconds(500), limit.Token);
            var urgent = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
                () => Console.WriteLine("Started urgent"), new() { Priority = 5, CancellationToken = limit.Token }),
                limit.Token));

            Console.WriteLine($"Queued: {executor.GetSnapshot().PendingCount}");
            Console.WriteLine("Expected routine before urgent if routine gained enough aging intervals.");
            release.TrySetResult();
            await Task.WhenAll(blocker.Completion, routine.Completion, urgent.Completion).WaitAsync(limit.Token);
        }
        finally
        {
            release.TrySetResult();
        }
    }
}
