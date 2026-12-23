using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobQueueEmptiedNotification : JobStateChangeNotification
{
    public required JobExecutorSnapshot Executor { get; init; }
}
