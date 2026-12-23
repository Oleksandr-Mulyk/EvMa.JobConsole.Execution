namespace EvMa.JobConsole.Execution.Policies;

public interface IJobOverflowPolicy
{
    JobOverflowDecision Evaluate(JobOverflowContext context);
}
