using System.Collections.Generic;

/// <summary>
/// Runs several tasks in order, as if they were one. Sequences can be interrupted, and they WILL NOT pick up where they left off. Do NOT sequence anything where interrupts matter.
/// </summary>

public class NpcTaskSequence : NpcTask
{
    private readonly Queue<NpcTask> remaining;
    private NpcTask current;

    public NpcTaskSequence(params NpcTask[] tasks) => remaining = new Queue<NpcTask>(tasks);

    protected override void OnStart() => Advance();

    protected override void OnTick()
    {
        current?.Tick();
        if (current is { IsDone: true }) Advance();
    }

    protected override void OnStop() => current?.Stop();

    // Look for the next task in the sequence to run it
    private void Advance()
    {
        current?.Stop();
        if (remaining.TryDequeue(out current)) current.Start(Npc);
        else Complete();
    }
}
