using EvMa.JobConsole.Execution.Policies;

namespace EvMa.JobConsole.Execution.Configuration;

public class JobRetryOptions
{
    public int MaxAttempts { get; set; } = 1;

    public JobRetryDelayMode DelayMode { get; set; }

    public TimeSpan Delay { get; set; }

    public TimeSpan MaxDelay { get; set; } = TimeSpan.MaxValue;

    public JobRetryJitter Jitter { get; set; }

    public bool RetryTimeouts { get; set; }

    public bool RetryCleanupFailures { get; set; }

    public bool RetryHookFailures { get; set; }

    public IJobRetryPolicy? Policy { get; set; }
}
