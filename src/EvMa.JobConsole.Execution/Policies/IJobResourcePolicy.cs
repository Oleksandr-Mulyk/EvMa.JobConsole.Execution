namespace EvMa.JobConsole.Execution.Policies;

public interface IJobResourcePolicy
{
    JobResourceDecision Evaluate(JobResourcePolicyContext context);
}
