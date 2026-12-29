using UnityEngine;

/// <summary>
/// Controls the logic and behaviour for the Lumberjack class.
/// Lumberjacks look for trees to fell within their workspace radius. If it's safe to do so, they chop these trees, then process them into packages that soldiers can bring back to gain the Wood resource.
/// </summary>

public class LumberjackBehaviour : ProfessionBehaviour
{
    public override void OnChangedFromThisProfession()
    {
        throw new System.NotImplementedException();
    }
    
    protected override void OnWorkspaceReached()
    {
        throw new System.NotImplementedException();
    }
}
