/// <summary>
/// Makes an NPC play its Idle animation and stand in place for some number of seconds.
/// </summary>

public class IdleTask : NpcTask
{
    private readonly float idleSeconds;
    private int ticksRemaining;

    public IdleTask(float idleSeconds)
    {
        this.idleSeconds = idleSeconds;
    }

    protected override void OnStart()
    {
        ticksRemaining = Ticks.FromSeconds(idleSeconds);
        Npc.PlayAnimation(AnimationKeys.Idle);
    }

    protected override void OnTick()
    {
        ticksRemaining--;
        
        if (ticksRemaining <= 0) Complete();
    }
}
