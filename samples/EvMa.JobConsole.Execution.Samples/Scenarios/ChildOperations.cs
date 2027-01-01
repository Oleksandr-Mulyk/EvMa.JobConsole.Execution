using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class ChildOperations
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions { MaxConcurrency = 2 });
        await using var single = new JobExecutor(new JobExecutorOptions { MaxConcurrency = 1 });
        var alone = Output.Accepted(await single.SubmitAsync(JobOperation.CreateAsync(async context =>
        {
            Output.Admission(await context.TryStartChildAsync(JobOperation.Create(() => { })));
        })));
        await alone.Completion.WaitAsync(TimeSpan.FromSeconds(5));

        var parent = JobOperation<JobOperationHandle>.CreateAsync(async context =>
        {
            var immediate = await context.TryStartChildAsync(JobOperation<int>.Create(() => 7));
            Output.Admission(immediate);
            if (immediate.TryGetValue(out var started))
            {
                Console.WriteLine($"Immediate child result: {await started.Completion}");
            }

            // Pass the queued handle to the caller so the parent can release its slot first.
            return Output.Accepted(await context.SubmitChildAsync(
                JobOperation.Create(() => Console.WriteLine("Queued child executed"))));
        });
        var parentHandle = Output.Accepted(await executor.SubmitAsync(parent));
        var queuedChild = await parentHandle.Completion;
        await queuedChild.Completion;
        Console.WriteLine($"Parent recorded on child: {queuedChild.Snapshot.ParentOperationId}");
    }
}
