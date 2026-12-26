namespace EvMa.JobConsole.Execution.Samples.Support;

internal static class Output
{
    internal static T Accepted<T>(JobAdmissionResult<T> admission) where T : notnull
    {
        Admission(admission);
        return admission.TryGetValue(out var value)
            ? value
            : throw new InvalidOperationException("The scenario requires an accepted operation or group.");
    }

    internal static void Admission<T>(JobAdmissionResult<T> admission) where T : notnull =>
        Console.WriteLine($"Admission: {admission.Status} {admission.Rejection?.Reason}");

    internal static void Command(JobCommandResult result) =>
        Console.WriteLine($"Command: {result.Status} {result.Rejection}");

    internal static async Task TerminalAsync(JobOperationHandleBase handle)
    {
        try
        {
            await handle.Completion;
        }
        catch (OperationCanceledException) when (handle.Completion.IsCanceled)
        {
            // Expected cancellation is reported through the terminal snapshot.
        }
        catch (TimeoutException) when (handle.Snapshot.State == JobOperationState.TimedOut)
        {
            // Expected timeout is reported through the terminal snapshot.
        }

        Console.WriteLine($"{handle.Id}: {handle.Snapshot.State} ({handle.Snapshot.PrimaryReason})");
    }
}
