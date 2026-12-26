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
        Output.Command(executor.Pause());
        var routine = Output.Accepted(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Started routine"), new() { Priority = 1 })));
        Output.Command(executor.SetPriority(routine, 4));
        // Accumulate several aging intervals before admitting the higher base priority.
        await Task.Delay(TimeSpan.FromMilliseconds(500));
        var urgent = Output.Accepted(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Started urgent"), new() { Priority = 5 })));

        Console.WriteLine($"Queued: {executor.GetSnapshot().PendingCount}");
        Output.Command(executor.Resume());
        await Task.WhenAll(routine.Completion, urgent.Completion);
    }
}
