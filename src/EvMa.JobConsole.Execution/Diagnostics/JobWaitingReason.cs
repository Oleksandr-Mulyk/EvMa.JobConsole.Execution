namespace EvMa.JobConsole.Execution.Diagnostics;

public enum JobWaitingReason
{
    ExecutorPaused,
    GroupPaused,
    ScheduledStart,
    RetryDelay,
    Dependencies,
    GlobalConcurrencyLimit,
    CategoryConcurrencyLimit,
    MutualExclusion,
    ResourceUnavailable,
    GlobalRateLimit,
    CategoryRateLimit,
    StarvationReservation,
    SelectionPolicy,
    ResourcePolicy,
    AwaitingDispatch,
}
