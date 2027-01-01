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
        await source.Completion;
        var left = Guid.NewGuid();
        var right = Guid.NewGuid();
        Output.Admission(await executor.SubmitAsync(new JobOperationBase[]
        {
            JobOperation.Create(() => { }, new() { Id = left, Dependencies = [new JobDependency(right)] }),
            JobOperation.Create(() => { }, new() { Id = right, Dependencies = [new JobDependency(left)] }),
        }));

        var failed = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
            () => throw new IOException("Missing input"))));
        try
        {
            await failed.Completion;
        }
        catch (IOException)
        {
            Console.WriteLine("Input failed.");
        }

        var report = JobOperation.Create(() => Console.WriteLine($"Input finished: {failed.Snapshot.State}"), new()
        {
            Dependencies = [new JobDependency(failed,
            [
                JobOperationState.Succeeded,
                JobOperationState.Faulted,
                JobOperationState.Canceled,
                JobOperationState.TimedOut,
                JobOperationState.Skipped,
            ])],
        });
        await Output.Accepted(await executor.SubmitAsync(report)).Completion;

        var recovery = JobOperation.Create(() => Console.WriteLine("Recovering"), new()
        {
            Dependencies = [new JobDependency(failed, [JobOperationState.Faulted])],
        });
        await Output.Accepted(await executor.SubmitAsync(recovery)).Completion;
        var blocked = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(() => { }, new()
        {
            Dependencies = [new JobDependency(failed, [JobOperationState.Succeeded])],
            UnsatisfiedDependencyPolicy = JobUnsatisfiedDependencyPolicy.Fault,
        })));
        try
        {
            await blocked.Completion;
        }
        catch (DependencyNotSatisfiedException) when (blocked.Snapshot.State == JobOperationState.Faulted)
        {
            Console.WriteLine("Required success was unavailable.");
        }

        var combined = JobOperation<string>.Create(context =>
        {
            if (!context.TryGetDependencyResult(source, out var count) ||
                !context.TryGetDependencyResult(label, out var unit))
            {
                throw new InvalidOperationException("Expected both results.");
            }

            return $"{count} {unit}";
        }, new()
        {
            Dependencies = [new JobDependency(source), new JobDependency(label, [JobOperationState.Succeeded])],
            DependencyMode = JobDependencyMode.All,
        });
        Console.WriteLine(await Output.Accepted(await executor.SubmitAsync(combined)).Completion);

        var fallback = JobOperation.Create(() => Console.WriteLine("One acceptable input is enough."), new()
        {
            Dependencies = [new JobDependency(source, [JobOperationState.Faulted]), new JobDependency(label)],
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
