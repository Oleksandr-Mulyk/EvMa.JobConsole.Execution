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
            foreach (var global in new[] { true, false })
            {
                await using var executor = new JobExecutor(
                    new JobExecutorOptions
                    {
                        MaxConcurrency = 3,
                        RateLimit = global ? limit : null,
                        Categories = [new JobCategoryOptions { Name = "export", RateLimit = global ? null : limit }],
                    });
                var clock = System.Diagnostics.Stopwatch.StartNew();
                JobOperation Start(string category) => JobOperation.Create(
                    () => Console.WriteLine(
                        $"{limit.GetType().Name} global={global} {category}: {clock.ElapsedMilliseconds}"),
                    new() { Category = category });
                var first = Output.Accepted(await executor.SubmitAsync(Start("export")));
                var second = Output.Accepted(await executor.SubmitAsync(Start("export")));
                var other = Output.Accepted(await executor.SubmitAsync(Start("import")));
                await Task.WhenAll(first.Completion, second.Completion, other.Completion);
            }
        }
    }
}
