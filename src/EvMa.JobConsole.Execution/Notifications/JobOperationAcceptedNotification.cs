using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobOperationAcceptedNotification : JobStateChangeNotification
{
    public required JobOperationSnapshot Operation { get; init; }
}
