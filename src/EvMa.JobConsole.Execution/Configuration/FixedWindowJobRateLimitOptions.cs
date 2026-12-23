namespace EvMa.JobConsole.Execution.Configuration;

public sealed class FixedWindowJobRateLimitOptions : JobRateLimitOptions
{
    public int PermitLimit { get; set; }

    public TimeSpan Window { get; set; }
}
