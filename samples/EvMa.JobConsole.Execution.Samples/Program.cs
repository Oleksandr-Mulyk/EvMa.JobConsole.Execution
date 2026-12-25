using EvMa.JobConsole.Execution.Samples.Support;

if (args is [] or ["--list"])
{
    foreach (var name in ScenarioCatalog.Entries.Keys)
    {
        Console.WriteLine(name);
    }

    return 0;
}

if (args is [var selection] && ScenarioCatalog.Entries.TryGetValue(selection, out var run))
{
    await run();
    return 0;
}

Console.Error.WriteLine("Select one scenario by name, or use --list.");
return 2;
