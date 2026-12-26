using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;
using Microsoft.Extensions.DependencyInjection;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class LifecycleHooksAndDi
{
    internal static async Task RunAsync()
    {
        var services = new ServiceCollection();
        services.AddScoped<AttemptService>();
        await using var provider = services.BuildServiceProvider();
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            Resources = [new JobResourceOptions { Name = "connection", Capacity = 1 }],
            Hooks = new JobLifecycleHooks
            {
                BeforeExecution = [context =>
                {
                    Console.WriteLine($"Before: {GetService(context).Id}");
                    return Task.CompletedTask;
                }],
                AfterFailure = [(context, _) => LogAsync(context, "Failure")],
                AfterTimeout = [(context, _) => LogAsync(context, "Timeout")],
                AfterCancellation = [(context, _) => LogAsync(context, "Cancellation")],
                AfterSuccess = [(context, outcome) =>
                {
                    Console.WriteLine($"After {outcome.State}: {GetService(context).Id}");
                    return Task.CompletedTask;
                }],
            },
        }, provider.GetRequiredService<IServiceScopeFactory>());

        foreach (var ownership in new[] { JobResourceOwnership.Attempt, JobResourceOwnership.Operation })
        {
            var operation = JobOperation.Create(context =>
            {
                Console.WriteLine($"{ownership} attempt {context.AttemptNumber}: {GetService(context).Id}");
                if (context.AttemptNumber == 1)
                {
                    throw new IOException("Retry in a fresh scope.");
                }
            }, new()
            {
                Resources = [new JobResourceRequirement("connection", 1)],
                Retry = new() { MaxAttempts = 2 },
                ResourceOwnership = ownership,
            });
            await Output.Accepted(await executor.SubmitAsync(operation)).Completion;
        }

        using var external = new CancellationTokenSource();
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelable = Output.Accepted(await executor.SubmitAsync(JobOperation.CreateAsync(context =>
        {
            started.TrySetResult();
            return Task.Delay(TimeSpan.FromSeconds(10), context.CancellationToken);
        }, new() { CancellationToken = external.Token })));
        try
        {
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
        }
        finally
        {
            external.Cancel();
        }

        await Output.TerminalAsync(cancelable);
        var timed = Output.Accepted(await executor.SubmitAsync(JobOperation.CreateAsync(
            context => Task.Delay(TimeSpan.FromSeconds(10), context.CancellationToken),
            new() { AttemptTimeout = TimeSpan.FromMilliseconds(100) })));
        await Output.TerminalAsync(timed);
    }

    private static Task LogAsync(JobExecutionContext context, string phase)
    {
        Console.WriteLine($"{phase}: {GetService(context).Id}");
        return Task.CompletedTask;
    }

    private static AttemptService GetService(JobExecutionContext context) =>
        (context.Services ?? throw new InvalidOperationException("Expected an attempt scope."))
        .GetRequiredService<AttemptService>();

    private sealed class AttemptService : IDisposable
    {
        public Guid Id { get; } = Guid.NewGuid();

        public void Dispose() => Console.WriteLine($"Disposed: {Id}");
    }
}
