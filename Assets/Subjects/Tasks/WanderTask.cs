/// <summary>
/// Walks to a point, x, at speed "speed", then idles for idleSeconds.
/// </summary>

public class WanderTask : NpcTaskSequence
{
    public WanderTask(float x, float speed, float idleSeconds)
        : base(new MoveToTask(x, speed, false), new IdleTask(idleSeconds)) {}
}
