using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class TimeConstraints
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions { MaxConcurrency = 4 });
        var now = TimeProvider.System.GetUtcNow();
        var shortDelay = TimeSpan.FromMilliseconds(200);
        var later = now.AddSeconds(3);
        JobOperationOptions[] constraints =
        [
            new() { NotBefore = now + shortDelay },
            new() { NotBefore = later, StartDeadline = now.AddSeconds(4), QueueTimeout = shortDelay },
            new() { AttemptTimeout = shortDelay },
            new() { OperationDeadline = now.AddSeconds(2) },
        ];

        var handles = new List<JobOperationHandle>();
        foreach (var options in constraints)
        {
            var work = JobOperation.CreateAsync(context => Task.Delay(
                options.NotBefore is null ? TimeSpan.FromSeconds(5) : TimeSpan.Zero,
                context.CancellationToken), options);
            handles.Add(Output.Accepted(await executor.SubmitAsync(work)));
        }

        await Task.WhenAll(handles.Select(Output.TerminalAsync));

        // Keep a ready operation pending past its start deadline by pausing dispatch.
        Output.Command(executor.Pause());
        var expired = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
            () => Console.WriteLine("Started"),
            new() { StartDeadline = TimeProvider.System.GetUtcNow().AddSeconds(1) })));
        await Task.Delay(TimeSpan.FromMilliseconds(1200));
        Output.Command(executor.Resume());
        await Output.TerminalAsync(expired);
    }
}
