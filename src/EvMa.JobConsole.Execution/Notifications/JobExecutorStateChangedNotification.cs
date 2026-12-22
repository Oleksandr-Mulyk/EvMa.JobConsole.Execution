using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobExecutorStateChangedNotification : JobStateChangeNotification
{
    public required JobExecutorSnapshot Executor { get; init; }
}
