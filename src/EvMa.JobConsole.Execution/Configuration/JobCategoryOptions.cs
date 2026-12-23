namespace EvMa.JobConsole.Execution.Configuration;

public class JobCategoryOptions
{
    public required string Name { get; set; }

    public int? MaxConcurrency { get; set; }

    public JobRateLimitOptions? RateLimit { get; set; }
}
