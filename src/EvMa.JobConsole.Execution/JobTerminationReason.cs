namespace EvMa.JobConsole.Execution;

public enum JobTerminationReason
{
    CancellationRequested,
    ExternalCancellation,
    GroupCancellation,
    QueueCleared,
    Shutdown,
    QueueTimeout,
    StartDeadline,
    AttemptTimeout,
    OperationDeadline,
    DependencyNotSatisfied,
    InfrastructureFailure,
}
