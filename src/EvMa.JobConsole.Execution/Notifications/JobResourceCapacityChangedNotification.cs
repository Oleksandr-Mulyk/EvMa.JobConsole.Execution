using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobResourceCapacityChangedNotification : JobStateChangeNotification
{
    public required JobResourceSnapshot Resource { get; init; }
}
