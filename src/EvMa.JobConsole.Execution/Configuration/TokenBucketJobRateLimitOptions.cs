namespace EvMa.JobConsole.Execution.Configuration;

public sealed class TokenBucketJobRateLimitOptions : JobRateLimitOptions
{
    public int TokenLimit { get; set; }

    public int TokensPerPeriod { get; set; }

    public TimeSpan ReplenishmentPeriod { get; set; }
}
