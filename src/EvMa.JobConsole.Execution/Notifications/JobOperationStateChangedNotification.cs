using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobOperationStateChangedNotification : JobStateChangeNotification
{
    public required JobOperationSnapshot Operation { get; init; }
}
