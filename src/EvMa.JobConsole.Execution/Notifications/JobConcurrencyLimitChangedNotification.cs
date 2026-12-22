using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobConcurrencyLimitChangedNotification : JobStateChangeNotification
{
    public required JobExecutorSnapshot Executor { get; init; }

    public JobCategorySnapshot? Category { get; init; }
}
