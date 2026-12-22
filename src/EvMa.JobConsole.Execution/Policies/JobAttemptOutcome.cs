namespace EvMa.JobConsole.Execution.Policies;

public sealed class JobAttemptOutcome
{
    public JobAttemptOutcome(
        JobAttemptState state,
        Exception? exception,
        bool cleanupFailed,
        bool hookFailed,
        TimeSpan duration) =>
        throw new NotImplementedException();

    public JobAttemptState State => throw new NotImplementedException();

    public Exception? Exception => throw new NotImplementedException();

    public bool CleanupFailed => throw new NotImplementedException();

    public bool HookFailed => throw new NotImplementedException();

    public TimeSpan Duration => throw new NotImplementedException();
}
