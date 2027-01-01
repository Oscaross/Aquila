using UnityEngine;

public class MoveToTask : NpcTask
{
    private readonly float targetX;
    private readonly float speed;
    private readonly bool isRunning;

    public MoveToTask(float targetX, float speed, bool isRunning)
    {
        this.targetX = targetX;
        this.speed = speed;
        this.isRunning = isRunning;
    }
    
    protected override void OnStart()
    {
        Npc.Pathfinder.PathfindTo(new Vector2(targetX, 0f), speed);
        Npc.PlayAnimation(isRunning ? AnimationKeys.Run : AnimationKeys.Walk);
    }

    protected override void OnTick()
    {
        if (!Npc.Pathfinder.IsMoving) Finish();
    }

    protected override void OnStop() => Npc.Pathfinder.StopPathfinding();
}
