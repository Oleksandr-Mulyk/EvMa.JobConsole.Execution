using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class ResourceCoordination
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 2,
            Resources = [new JobResourceOptions { Name = "writer", Capacity = 1 }],
            Hooks = new JobLifecycleHooks
            {
                AfterSuccess = [(context, _) =>
                {
                    Console.WriteLine($"Cleanup for {context.OperationId}");
                    return Task.CompletedTask;
                }],
            },
        });
        var handles = new List<JobOperationHandle>();
        for (var index = 1; index <= 2; index++)
        {
            var part = index;
            var operation = JobOperation.CreateAsync(async context =>
            {
                Console.WriteLine($"Writing part {part}");
                await Task.Delay(TimeSpan.FromMilliseconds(50), context.CancellationToken);
            }, new()
            {
                Resources = [new JobResourceRequirement("writer", 1)],
                MutexKey = "inventory.csv",
                ResourceOwnership = JobResourceOwnership.Operation,
            });
            handles.Add(Output.Accepted(await executor.SubmitAsync(operation)));
        }

        Output.Command(executor.SetResourceCapacity("writer", 2));
        Output.Command(executor.ReevaluateResourcePolicy());
        await Task.WhenAll(handles.Select(handle => handle.Completion));
    }
}
