using UnityEngine;

/// <summary>
/// Enables a Lumberjack to position at a tree and chop it
/// </summary>

public class HarvestTreeTask : NpcTask
{
    private readonly FellableTree tree;
    private int ticksToSwing;
    private float secondsPerSwing;
    
    public HarvestTreeTask(FellableTree target)
    {
        tree = target;
    }

    protected override void OnStart()
    {
        secondsPerSwing = Npc.ProfessionDefinition.GetAnimationSeconds(AnimationKeys.LumberjackHarvest);
        ticksToSwing = Ticks.FromSeconds(secondsPerSwing);
        
        Npc.PlayAnimation(AnimationKeys.LumberjackHarvest);
    }

    protected override void OnTick()
    {
        if (!tree || !tree.IsMarkedForFelling || tree.WorkPhase != FellableTreeWorkPhase.Harvesting)
        {
            Complete();
            return;
        }

        if (--ticksToSwing > 0) return;
        
        // we're in the next animation cycle now, so do more work
        ticksToSwing = Ticks.FromSeconds(secondsPerSwing);
        tree.DoWork(WorkPerSwing());
        
    }

    protected override void OnCompleted()
    {
        Debug.Log("Logs are ready to be collected!");
    }
    
    // this means we'll always do the same amount of work per second regardless of how long the animation takes
    private int WorkPerSwing() =>
        Mathf.Max(1, Mathf.RoundToInt(Npc.ProfessionDefinition.workPerSecond * secondsPerSwing));
}