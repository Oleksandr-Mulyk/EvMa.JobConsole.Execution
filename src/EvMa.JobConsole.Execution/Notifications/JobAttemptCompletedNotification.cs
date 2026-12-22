using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobAttemptCompletedNotification : JobStateChangeNotification
{
    public required JobOperationSnapshot Operation { get; init; }

    public int AttemptNumber { get; init; }

    public JobAttemptState State { get; init; }

    public TimeSpan Duration { get; init; }
}
