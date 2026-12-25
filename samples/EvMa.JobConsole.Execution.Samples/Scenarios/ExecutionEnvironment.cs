using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class ExecutionEnvironment
{
    internal static async Task RunAsync()
    {
        var scheduler = new ConcurrentExclusiveSchedulerPair();
        try
        {
            var ambient = new AsyncLocal<string?> { Value = "import request" };
            await using var executor = new JobExecutor(new JobExecutorOptions
            {
                TimeProvider = TimeProvider.System,
                TaskScheduler = scheduler.ExclusiveScheduler,
                ContextFlow = JobExecutionContextFlow.Suppress,
            });
            var operation = JobOperation.Create(context =>
            {
                Console.WriteLine($"UTC: {context.TimeProvider.GetUtcNow():O}");
                Console.WriteLine($"Exclusive scheduler: {TaskScheduler.Current == scheduler.ExclusiveScheduler}");
                Console.WriteLine($"Ambient value: {ambient.Value ?? "(absent)"}");
            });
            await Output.Accepted(await executor.SubmitAsync(operation)).Completion;
        }
        finally
        {
            scheduler.Complete();
            await scheduler.Completion;
        }
    }
}
