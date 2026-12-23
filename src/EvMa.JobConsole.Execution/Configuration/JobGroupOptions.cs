namespace EvMa.JobConsole.Execution.Configuration;

public class JobGroupOptions
{
    public Guid? Id { get; set; }

    public JobGroupFailurePolicy FailurePolicy { get; set; }

    public IEnumerable<JobOperationState> FailureTriggers { get; set; } =
        [JobOperationState.Faulted, JobOperationState.TimedOut];
}
