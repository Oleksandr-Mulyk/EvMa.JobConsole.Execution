namespace EvMa.JobConsole.Execution.Policies;

public interface IJobRetryPolicy
{
    JobRetryDecision Evaluate(JobRetryContext context);
}
