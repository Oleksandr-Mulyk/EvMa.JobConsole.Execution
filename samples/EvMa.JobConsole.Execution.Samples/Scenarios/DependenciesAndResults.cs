using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class DependenciesAndResults
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var source = Output.Accepted(await executor.SubmitAsync(JobOperation<int>.Create(() => 12)));
        var label = Output.Accepted(await executor.SubmitAsync(JobOperation<string>.Create(() => "rows")));
        var combined = JobOperation<string>.Create(context =>
        {
            if (!context.TryGetDependencyResult(source, out var count) ||
                !context.TryGetDependencyResult<string>(label.Id, out var unit))
            {
                throw new InvalidOperationException("Expected both results.");
            }

            return $"{count} {unit}";
        }, new()
        {
            Dependencies = [new JobDependency(source), new JobDependency(label.Id, [JobOperationState.Succeeded])],
            DependencyMode = JobDependencyMode.All,
        });
        Console.WriteLine(await Output.Accepted(await executor.SubmitAsync(combined)).Completion);

        var fallback = JobOperation.Create(() => Console.WriteLine("One acceptable input is enough."), new()
        {
            Dependencies = [new JobDependency(source, [JobOperationState.Faulted]), new JobDependency(label.Id)],
            DependencyMode = JobDependencyMode.Any,
            UnsatisfiedDependencyPolicy = JobUnsatisfiedDependencyPolicy.Skip,
        });
        await Output.Accepted(await executor.SubmitAsync(fallback)).Completion;
        var skipped = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
            () => Console.WriteLine("Processing failed input"),
            new()
            {
                Dependencies = [new JobDependency(source, [JobOperationState.Faulted])],
                UnsatisfiedDependencyPolicy = JobUnsatisfiedDependencyPolicy.Skip,
            })));
        try
        {
            await skipped.Completion;
        }
        catch (DependencyNotSatisfiedException) when (skipped.Snapshot.State == JobOperationState.Skipped)
        {
            Console.WriteLine($"Dependent operation: {skipped.Snapshot.State}");
        }
    }
}
