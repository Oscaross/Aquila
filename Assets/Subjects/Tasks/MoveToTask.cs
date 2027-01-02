using UnityEngine;

public class MoveToTask : NpcTask
{
    private readonly float targetX;
    private readonly bool isRunning;

    public MoveToTask(float targetX, bool isRunning)
    {
        this.targetX = targetX;
        this.isRunning = isRunning;
    }
    
    protected override void OnStart()
    {
        var def = Npc.ProfessionDefinition;
        Npc.Pathfinder.PathfindTo(new Vector2(targetX, 0f), isRunning ? def.runSpeed : def.walkSpeed);
        Npc.PlayAnimation(isRunning ? AnimationKeys.Run : AnimationKeys.Walk);
    }

    protected override void OnTick()
    {
        if (!Npc.Pathfinder.IsMoving) Complete();
    }

    protected override void OnStop() => Npc.Pathfinder.StopPathfinding();
}
