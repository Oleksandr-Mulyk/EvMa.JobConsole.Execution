using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobShutdownPolicyChangedNotification : JobStateChangeNotification
{
    public required JobExecutorSnapshot Executor { get; init; }
}
