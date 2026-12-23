namespace EvMa.JobConsole.Execution;

public enum JobShutdownPolicy
{
    Drain,
    FinishRunning,
    CancelAll,
}
