using EvMa.JobConsole.Execution.Diagnostics;

namespace EvMa.JobConsole.Execution.Notifications;

public sealed record JobGroupCreatedNotification : JobStateChangeNotification
{
    public required JobGroupSnapshot Group { get; init; }
}
