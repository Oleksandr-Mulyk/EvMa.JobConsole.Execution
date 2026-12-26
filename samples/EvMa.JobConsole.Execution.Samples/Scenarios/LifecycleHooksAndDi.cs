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
                AfterSuccess = [(context, outcome) =>
                {
                    Console.WriteLine($"After {outcome.State}: {GetService(context).Id}");
                    return Task.CompletedTask;
                }],
            },
        }, provider.GetRequiredService<IServiceScopeFactory>());

        for (var index = 0; index < 2; index++)
        {
            var operation = JobOperation.Create(context => Console.WriteLine($"Body: {GetService(context).Id}"), new()
            {
                Resources = [new JobResourceRequirement("connection", 1)],
                ResourceOwnership = JobResourceOwnership.Attempt,
            });
            await Output.Accepted(await executor.SubmitAsync(operation)).Completion;
        }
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
