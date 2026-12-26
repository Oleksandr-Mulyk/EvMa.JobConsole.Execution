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
            QueueCapacity = 1,
            OverflowMode = JobOverflowMode.Custom,
            OverflowPolicy = new RejectOverflow(),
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
        }, new() { Retry = new JobRetryOptions { MaxAttempts = 2, Policy = new RetryIo() } });

        Output.Command(executor.Pause());
        var accepted = Output.Accepted(await executor.SubmitAsync(operation));
        Output.Admission(await executor.SubmitAsync(JobOperation.Create(() => Console.WriteLine("Overflow"))));
        Output.Command(executor.Resume());
        resourcePolicy.Open = true;
        Output.Command(executor.ReevaluateResourcePolicy());
        await accepted.Completion;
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

        public JobResourceDecision Evaluate(JobResourcePolicyContext context) =>
            open ? JobResourceDecision.Allow : JobResourceDecision.Defer;
    }

    private sealed class RejectOverflow : IJobOverflowPolicy
    {
        public JobOverflowDecision Evaluate(JobOverflowContext context) => JobOverflowDecision.Reject;
    }

    private sealed class RetryIo : IJobRetryPolicy
    {
        public JobRetryDecision Evaluate(JobRetryContext context) =>
            context.AttemptNumber < context.MaxAttempts && context.Outcome.Exception is IOException
                ? JobRetryDecision.Retry(TimeSpan.FromMilliseconds(50))
                : JobRetryDecision.Stop();
    }
}
