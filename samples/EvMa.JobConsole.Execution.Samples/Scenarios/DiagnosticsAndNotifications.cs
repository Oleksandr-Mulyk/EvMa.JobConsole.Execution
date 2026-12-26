using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Notifications;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class DiagnosticsAndNotifications
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor(new JobExecutorOptions
        {
            Notifications = new JobNotificationOptions { BufferCapacity = 2, MaxSubscribers = 1 },
        });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var lostChanges = false;
        await using (var stream = executor.SubscribeAsync(JobSubscriptionMode.SnapshotAndChanges, bufferCapacity: 2,
            cancellationToken: timeout.Token).GetAsyncEnumerator())
        {
            if (await stream.MoveNextAsync() && stream.Current is JobInitialSnapshot initial)
            {
                Console.WriteLine($"Initial watermark: {initial.SequenceWatermark}");
            }

            Output.Command(executor.Pause());
            Output.Command(executor.Resume());
            Output.Command(executor.CloseAdmission());
            Output.Command(executor.OpenAdmission());
            Output.Command(executor.Pause());
            if (await stream.MoveNextAsync())
            {
                if (stream.Current is JobNotificationGap gap)
                {
                    lostChanges = true;
                    Console.WriteLine($"Lost notifications: {gap.LostCount}");
                }
                else if (stream.Current is JobStateChangeNotification change)
                {
                    Console.WriteLine($"Observed sequence: {change.SequenceNumber}");
                }
            }
        }

        if (lostChanges)
        {
            await using var recovery = executor.SubscribeAsync(JobSubscriptionMode.SnapshotAndChanges,
                cancellationToken: timeout.Token).GetAsyncEnumerator();
            if (await recovery.MoveNextAsync() && recovery.Current is JobInitialSnapshot fresh)
            {
                Console.WriteLine($"Rebuilt view at {fresh.SequenceWatermark}, paused: {fresh.Executor.IsPaused}");
            }
        }

        Console.WriteLine($"Current version: {executor.GetSnapshot().StateVersion}");
        Output.Command(executor.Resume());
    }
}
