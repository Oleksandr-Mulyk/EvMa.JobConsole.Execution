using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Policies;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class CustomPolicies
{
    internal static async Task RunAsync()
    {
        var resourcePolicy = new MaintenanceGate();
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            MaxConcurrency = 1,
            QueueCapacity = 2,
            Resources = [new JobResourceOptions { Name = "disk", Capacity = 1 }],
            OverflowMode = JobOverflowMode.Custom,
            OverflowPolicy = new ResourceOverflow(),
            SelectionPolicy = new OldestEligible(),
            ResourcePolicy = resourcePolicy,
        });
        var operation = JobOperation.Create(context =>
        {
            if (context.AttemptNumber == 1)
            {
                throw new IOException("Temporary file unavailable.");
            }

            Console.WriteLine("File is ready.");
        }, new()
        {
            Resources = [new JobResourceRequirement("disk", 1)],
            Retry = new JobRetryOptions { MaxAttempts = 2, Policy = new RetryIo() },
        });

        Output.Command(executor.Pause());
        var accepted = Output.Accepted(await executor.SubmitAsync(operation));
        var peer = Output.Accepted(await executor.SubmitAsync(JobOperation.Create(
            () => Console.WriteLine("Second candidate"),
            new() { Resources = [new JobResourceRequirement("disk", 1)] })));
        using var request = new CancellationTokenSource();
        var waiting = executor.SubmitAsync(JobOperation.Create(() => { },
            new() { Resources = [new JobResourceRequirement("disk", 1)] }), request.Token);
        Console.WriteLine($"Resource request waiting: {!waiting.IsCompleted}");
        request.Cancel();
        Output.Admission(await waiting.WaitAsync(TimeSpan.FromSeconds(5)));
        Output.Admission(await executor.SubmitAsync(JobOperation.Create(() => Console.WriteLine("Overflow"))));
        Output.Command(executor.Resume());
        await resourcePolicy.Deferred.Task.WaitAsync(TimeSpan.FromSeconds(5));
        resourcePolicy.Open = true;
        Output.Command(executor.ReevaluateResourcePolicy());
        await Task.WhenAll(accepted.Completion, peer.Completion).WaitAsync(TimeSpan.FromSeconds(5));
    }

    private sealed class OldestEligible : IJobSelectionPolicy
    {
        public Guid Select(JobSelectionContext context) =>
            context.Candidates.OrderBy(candidate => candidate.AdmissionOrder).First().OperationId;
    }

    private sealed class MaintenanceGate : IJobResourcePolicy
    {
        private volatile bool open;

        internal bool Open { set => open = value; }

        internal TaskCompletionSource Deferred { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public JobResourceDecision Evaluate(JobResourcePolicyContext context)
        {
            if (open)
            {
                return JobResourceDecision.Allow;
            }

            Deferred.TrySetResult();
            return JobResourceDecision.Defer;
        }
    }

    private sealed class ResourceOverflow : IJobOverflowPolicy
    {
        public JobOverflowDecision Evaluate(JobOverflowContext context) =>
            context.Operations.Any(candidate => candidate.Resources.Length > 0)
                ? JobOverflowDecision.Wait
                : JobOverflowDecision.Reject;
    }

    private sealed class RetryIo : IJobRetryPolicy
    {
        public JobRetryDecision Evaluate(JobRetryContext context) =>
            context.AttemptNumber < context.MaxAttempts && context.Outcome.Exception is IOException
                ? JobRetryDecision.Retry(TimeSpan.FromMilliseconds(50))
                : JobRetryDecision.Stop();
    }
}
