using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class FailureAndRetries
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var operation = JobOperation<string>.Create(context =>
        {
            Console.WriteLine($"{context.OperationId}: attempt {context.AttemptNumber}");
            return context.AttemptNumber == 1
                ? throw new IOException("Temporary import failure.")
                : "Imported";
        }, new()
        {
            Retry = new JobRetryOptions
            {
                MaxAttempts = 2,
                DelayMode = JobRetryDelayMode.Fixed,
                Delay = TimeSpan.FromMilliseconds(100),
            },
        });
        var handle = Output.Accepted(await executor.SubmitAsync(operation));
        Console.WriteLine($"{handle.Id}: {await handle.Completion}");
    }
}
