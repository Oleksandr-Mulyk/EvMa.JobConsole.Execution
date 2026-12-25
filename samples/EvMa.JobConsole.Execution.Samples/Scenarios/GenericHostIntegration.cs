using EvMa.JobConsole.Execution.DependencyInjection;
using EvMa.JobConsole.Execution.Hosting;
using EvMa.JobConsole.Execution.Samples.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class GenericHostIntegration
{
    internal static async Task RunAsync()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddJobExecutor(options => options.MaxConcurrency = 2);
        builder.Services.AddKeyedJobExecutor("reports", options => options.MaxConcurrency = 1);
        builder.Services.AddJobExecutorHosting(JobShutdownPolicy.Drain);
        builder.Services.AddKeyedJobExecutorHosting("reports", JobShutdownPolicy.FinishRunning);
        using var host = builder.Build();
        var general = host.Services.GetRequiredService<IJobExecutor>();
        var reports = host.Services.GetRequiredKeyedService<IJobExecutor>("reports");
        await host.StartAsync();
        try
        {
            var first = Output.Accepted(await general.SubmitAsync(
                JobOperation.Create(() => Console.WriteLine("General work"))));
            var second = Output.Accepted(await reports.SubmitAsync(
                JobOperation.Create(() => Console.WriteLine("Report work"))));
            await Task.WhenAll(first.Completion, second.Completion);
        }
        finally
        {
            await host.StopAsync();
        }
    }
}
