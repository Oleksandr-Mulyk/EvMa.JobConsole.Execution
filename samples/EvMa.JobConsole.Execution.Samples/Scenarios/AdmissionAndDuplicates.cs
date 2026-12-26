using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class AdmissionAndDuplicates
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            QueueCapacity = 2,
            OverflowMode = JobOverflowMode.Reject,
            DuplicatePolicy = JobDuplicatePolicy.Reject,
        });
        Output.Command(executor.Pause());
        var first = JobOperation.Create(() => Console.WriteLine("Daily report"), new() { DuplicateKey = "daily" });
        Output.Admission(await executor.SubmitAsync(first));
        Output.Admission(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Duplicate report"), new() { DuplicateKey = "daily" })));
        Output.Admission(await executor.SubmitAsync(
            new JobOperationBase[] { JobOperation.Create(() => Console.WriteLine("Weekly report")) }));
        Output.Admission(await executor.SubmitAsync(JobOperation.Create(() => Console.WriteLine("Overflow"))));
        Console.WriteLine($"Cleared: {executor.ClearQueue().CanceledCount}");
        using var canceled = new CancellationTokenSource();
        canceled.Cancel();
        Output.Admission(await executor.SubmitAsync(first, canceled.Token));
        Output.Command(executor.Resume());
        await Output.Accepted(await executor.SubmitAsync(first)).Completion;
        await Output.Accepted(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Reused daily"), new() { DuplicateKey = "daily" }))).Completion;

        await using var waiting = new JobExecutor(new JobExecutorOptions
        {
            QueueCapacity = 1,
            OverflowMode = JobOverflowMode.Wait,
        });
        Output.Command(waiting.Pause());
        var queued = Output.Accepted(await waiting.SubmitAsync(JobOperation.Create(() => { })));
        using var request = new CancellationTokenSource();
        var pending = waiting.SubmitAsync(JobOperation.Create(() => { }), request.Token);
        Console.WriteLine($"Waiting for capacity: {!pending.IsCompleted}");
        request.Cancel();
        Output.Admission(await pending.WaitAsync(TimeSpan.FromSeconds(5)));
        Output.Command(waiting.Resume());
        await queued.Completion;
    }
}
