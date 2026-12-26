using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class RateLimiting
{
    internal static async Task RunAsync()
    {
        var period = TimeSpan.FromMilliseconds(400);
        JobRateLimitOptions[] limits =
        [
            new FixedWindowJobRateLimitOptions { PermitLimit = 1, Window = period },
            new SlidingWindowJobRateLimitOptions { PermitLimit = 1, Window = period, SegmentsPerWindow = 2 },
            new TokenBucketJobRateLimitOptions { TokenLimit = 1, TokensPerPeriod = 1, ReplenishmentPeriod = period },
        ];

        foreach (var limit in limits)
        {
            await using var executor = new JobExecutor(
                new JobExecutorOptions { MaxConcurrency = 2, RateLimit = limit });
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var operation = new Func<JobOperation>(() => JobOperation.Create(
                () => Console.WriteLine($"{limit.GetType().Name}: started at {clock.ElapsedMilliseconds} ms")));
            var first = Output.Accepted(await executor.SubmitAsync(operation()));
            var second = Output.Accepted(await executor.SubmitAsync(operation()));
            await Task.WhenAll(first.Completion, second.Completion);
        }
    }
}
