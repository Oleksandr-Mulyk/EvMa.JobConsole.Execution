namespace EvMa.JobConsole.Execution;

public enum JobOperationState
{
    Pending,
    Running,
    Succeeded,
    Faulted,
    Canceled,
    TimedOut,
    Skipped,
}
