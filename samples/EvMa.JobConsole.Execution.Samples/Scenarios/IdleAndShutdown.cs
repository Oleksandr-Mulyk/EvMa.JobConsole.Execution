using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class IdleAndShutdown
{
    internal static async Task RunAsync()
    {
        foreach (var policy in new[]
        {
            JobShutdownPolicy.Drain, JobShutdownPolicy.FinishRunning, JobShutdownPolicy.CancelAll
        })
        {
            await using var executor = new JobExecutor();
            Output.Command(executor.CloseAdmission());
            Output.Admission(await executor.SubmitAsync(JobOperation.Create(() => Console.WriteLine("Closed"))));
            await executor.WaitForIdleAsync();
            Console.WriteLine($"Idle: {executor.GetSnapshot().IsIdle}, completion: {executor.Completion.IsCompleted}");
            Output.Command(executor.OpenAdmission());

            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var running = Output.Accepted(await executor.SubmitAsync(
            JobOperation.CreateAsync(async context =>
            {
                started.SetResult();
                await release.Task.WaitAsync(context.CancellationToken);
            })));
            await started.Task;
            var queued = Output.Accepted(await executor.SubmitAsync(
                JobOperation.Create(() => Console.WriteLine("Drained queued work"))));
            Console.WriteLine($"Stopping with {policy}");
            Output.Command(executor.Stop(policy));
            if (policy != JobShutdownPolicy.CancelAll)
            {
                release.SetResult();
            }

            await Task.WhenAll(Output.TerminalAsync(running), Output.TerminalAsync(queued));
            await executor.Completion;
        }
    }
}
