namespace EvMa.JobConsole.Execution.Configuration;

public class JobNotificationOptions
{
    public int MaxSubscribers { get; set; } = 32;

    public int BufferCapacity { get; set; } = 1024;

    public int MaxBufferCapacity { get; set; } = 8192;
}
