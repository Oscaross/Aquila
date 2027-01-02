/// <summary>
/// 
/// </summary>

public abstract class NpcTask
{
    protected LegionSubject Npc { get; private set; }
    public bool IsDone { get; private set; }

    /// <summary>
    /// Makes the NPC begin executing this task.
    /// </summary>
    /// <param name="npc">The NPC performing the task.</param>
    public void Start(LegionSubject npc)
    {
        Npc = npc;
        IsDone = false;
        OnStart();
    }

    /// <summary>
    /// To be called from a Subject's FixedUpdate so that the task actually progresses frame-by-frame.
    /// </summary>
    public void Tick() => OnTick();
    /// <summary>
    /// Halts the task immediately without completing.
    /// </summary>
    public void Stop() => OnStop();

    /// <summary>
    /// Complete the task successfully.
    /// </summary>
    protected void Complete()
    {
        IsDone = true;
        OnCompleted();
    }

    /// <summary>
    /// Called immediately after starting this task.
    /// </summary>
    protected virtual void OnStart() {}
    /// <summary>
    /// Called immediately after each Tick() call while this task is active.
    /// </summary>
    protected virtual void OnTick() {}
    /// <summary>
    /// Called immediately after stopping this task unsucessfully.
    /// </summary>
    protected virtual void OnStop() {}
    /// <summary>
    /// Called immediately after successfully completing this task.
    /// </summary>
    protected virtual void OnCompleted() {}


}
