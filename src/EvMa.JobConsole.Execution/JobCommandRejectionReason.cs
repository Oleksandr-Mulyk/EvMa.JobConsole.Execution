namespace EvMa.JobConsole.Execution;

public enum JobCommandRejectionReason
{
    ExecutorStopping,
    ExecutorStopped,
    OperationNotPending,
    OperationCompleted,
    GroupClosing,
    GroupCompleted,
    ShutdownPolicyDowngrade,
}
