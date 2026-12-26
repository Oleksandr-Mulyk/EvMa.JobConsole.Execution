using EvMa.JobConsole.Execution.Configuration;
using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class Groups
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var empty = Output.Accepted(executor.CreateGroup());
        Console.WriteLine($"Open empty group completed: {empty.Completion.IsCompleted}");
        Output.Command(executor.CloseGroup(empty));
        await empty.Completion;

        Output.Command(executor.Pause());
        var group = Output.Accepted(await executor.CreateGroupAsync(
            [JobOperation.Create(() => Console.WriteLine("Opened batch")), JobOperation<int>.Create(() => 7)]));
        Output.Command(executor.PauseGroup(group.Group));
        Output.Command(executor.Resume());
        Console.WriteLine($"Paused members: {group.Operations.Count(item => !item.Completion.IsCompleted)}");
        Output.Command(executor.ResumeGroup(group.Group));
        var total = Output.Accepted(await executor.SubmitAsync(
            JobOperation<int>.Create(() => 24, new() { GroupId = group.Group.Id })));
        Output.Command(executor.CloseGroup(group.Group));
        await group.Group.Completion;
        foreach (var member in group.Operations)
        {
            await member.Completion;
        }

        Console.WriteLine($"Group successes: {group.Group.Snapshot.SucceededCount}, total: {await total.Completion}");

        Output.Command(executor.Pause());
        var canceled = Output.Accepted(await executor.CreateGroupAsync(
            [JobOperation.Create(() => Console.WriteLine("Queued batch member"))]));
        Output.Command(executor.CancelGroup(canceled.Group));
        Output.Command(executor.CloseGroup(canceled.Group));
        await canceled.Group.Completion;
        await Output.TerminalAsync(canceled.Operations[0]);
        await using var serial = new JobExecutor(new() { MaxConcurrency = 1 });
        Output.Command(serial.Pause());
        var batch = Output.Accepted(await serial.CreateGroupAsync(
            [JobOperation.Create(() => throw new IOException("Batch failed")),
             JobOperation<int>.Create(() => 99)],
            new() { FailurePolicy = JobGroupFailurePolicy.CancelRemaining }));
        Output.Command(serial.CloseGroup(batch.Group));
        Output.Command(serial.Resume());
        try
        {
            await batch.Operations[0].Completion;
        }
        catch (IOException)
        {
            Console.WriteLine("First member failed.");
        }

        await Output.TerminalAsync(batch.Operations[1]);
    }
}
