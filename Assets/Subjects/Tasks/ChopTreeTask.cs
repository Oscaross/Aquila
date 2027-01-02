using UnityEngine;

/// <summary>
/// Enables a Lumberjack to position at a tree and chop it
/// </summary>

public class ChopTreeTask : NpcTask
{
    private readonly FellableTree tree;
    private int ticksToSwing;
    private float secondsPerSwing;
    
    public ChopTreeTask(FellableTree target)
    {
        tree = target;
    }

    protected override void OnStart()
    {
        secondsPerSwing = Npc.ProfessionDefinition.GetAnimationSeconds(AnimationKeys.LumberjackChop);
        ticksToSwing = Ticks.FromSeconds(secondsPerSwing);
        
        // face the tree while we chop
        var shouldFace = DirectionExtensions.FromDelta(tree.transform.position.x - Npc.transform.position.x);
        Npc.Pathfinder.SetFacing(shouldFace);
        
        Npc.PlayAnimation(AnimationKeys.LumberjackChop);
    }

    protected override void OnTick()
    {
        if (!tree || !tree.IsMarkedForFelling || tree.WorkPhase != FellableTreeWorkPhase.CuttingDown)
        {
            Complete();
            return;
        }

        if (--ticksToSwing > 0) return;
        
        // we're in the next animation cycle now, so do more work
        ticksToSwing = Ticks.FromSeconds(secondsPerSwing);
        tree.DoWork(WorkPerSwing());
        
    }
    
    // this means we'll always do the same amount of work per second regardless of how long the animation takes
    private int WorkPerSwing() =>
        Mathf.Max(1, Mathf.RoundToInt(Npc.ProfessionDefinition.workPerSecond * secondsPerSwing));
}
