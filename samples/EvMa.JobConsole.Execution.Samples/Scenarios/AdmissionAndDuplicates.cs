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
    }
}
