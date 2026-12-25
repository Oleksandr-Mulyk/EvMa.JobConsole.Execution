using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class CancellationAndQueueControl
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var running = Output.Accepted(await executor.SubmitAsync(
            JobOperation.CreateAsync(async context =>
        {
            started.SetResult();
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, context.CancellationToken);
            }
            finally
            {
                Console.WriteLine("Running operation cleaned up.");
            }
        })));
        await started.Task;
        Output.Command(executor.Pause());
        var queued = Output.Accepted(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Queued"))));
        var cleared = Output.Accepted(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Cleared"))));
        Output.Command(executor.Cancel(queued));
        Console.WriteLine($"Clear count: {executor.ClearQueue().CanceledCount}");
        Output.Command(executor.Cancel(running));
        Output.Command(executor.Resume());
        await Task.WhenAll(Output.TerminalAsync(running), Output.TerminalAsync(queued), Output.TerminalAsync(cleared));
    }
}
