namespace EvMa.JobConsole.Execution;

public enum JobAdmissionRejectionReason
{
    AdmissionClosed,
    ExecutorStopping,
    ExecutorStopped,
    QueueCapacityExceeded,
    AdmissionWaiterLimitReached,
    DuplicateOperationId,
    DuplicateGroupId,
    DuplicateOperationKey,
    GroupNotFound,
    GroupClosed,
    DependencyNotFound,
    DependencyCycle,
    OverflowPolicyRejected,
    OverflowPolicyFailed,
    AdmissionOrderExhausted,
    ParentAttemptInactive,
    ImmediateExecutionUnavailable,
    ChildRequestLimitReached,
}
