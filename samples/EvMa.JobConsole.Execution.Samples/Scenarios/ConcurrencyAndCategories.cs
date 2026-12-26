using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class ConcurrencyAndCategories
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 2,
            Categories = [new JobCategoryOptions { Name = "image", MaxConcurrency = 1 }],
        });
        var firstStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var first = Output.Accepted(await executor.SubmitAsync(JobOperation.CreateAsync(async context =>
        {
            firstStarted.SetResult();
            await release.Task.WaitAsync(context.CancellationToken);
        }, new() { Category = "image" })));
        await firstStarted.Task;
        var second = Output.Accepted(await executor.SubmitAsync(
            JobOperation.Create(() => Console.WriteLine("Second image started"), new() { Category = "image" })));
        if (executor.TryGetCategorySnapshot("image", out var category))
        {
            Console.WriteLine($"Images running: {category.RunningCount}, pending: {category.PendingCount}");
        }

        Output.Command(executor.SetMaxConcurrency(3));
        Output.Command(executor.SetCategoryMaxConcurrency("image", 2));
        try
        {
            await second.Completion;
        }
        finally
        {
            release.TrySetResult();
        }

        await first.Completion;
    }
}
