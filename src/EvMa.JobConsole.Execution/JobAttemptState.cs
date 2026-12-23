namespace EvMa.JobConsole.Execution;

public enum JobAttemptState
{
    Running,
    Succeeded,
    Faulted,
    Canceled,
    TimedOut,
}
