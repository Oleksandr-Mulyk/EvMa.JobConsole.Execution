using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class BasicExecution
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var announce = JobOperation.Create(() => Console.WriteLine("Starting report"));
        var flush = JobOperation.CreateAsync(async () =>
        {
            await Task.Yield();
            Console.WriteLine("Flushed report");
        });
        var count = JobOperation<int>.Create(() => 3);
        var title = JobOperation<string>.CreateAsync(() => Task.FromResult("Inventory"));

        await Output.Accepted(await executor.SubmitAsync(announce)).Completion;
        await Output.Accepted(await executor.SubmitAsync(flush)).Completion;
        Console.WriteLine(await Output.Accepted(await executor.SubmitAsync(count)).Completion);
        Console.WriteLine(await Output.Accepted(await executor.SubmitAsync(title)).Completion);
    }
}
