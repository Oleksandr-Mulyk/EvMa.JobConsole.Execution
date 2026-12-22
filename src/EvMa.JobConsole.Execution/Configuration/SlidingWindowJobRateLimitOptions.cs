namespace EvMa.JobConsole.Execution.Configuration;

public sealed class SlidingWindowJobRateLimitOptions : JobRateLimitOptions
{
    public int PermitLimit { get; set; }

    public TimeSpan Window { get; set; }

    public int SegmentsPerWindow { get; set; }
}
