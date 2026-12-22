namespace EvMa.JobConsole.Execution.Policies;

public interface IJobSelectionPolicy
{
    Guid Select(JobSelectionContext context);
}
