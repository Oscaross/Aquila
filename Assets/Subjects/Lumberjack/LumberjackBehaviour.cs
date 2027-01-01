/// <summary>
/// Controls the logic and behaviour for the Lumberjack class.
/// Lumberjacks look for trees to fell within their workspace radius. If it's safe to do so, they chop these trees, then process them into packages that soldiers can bring back to gain the Wood resource.
/// </summary>

public class LumberjackBehaviour : ProfessionBehaviour
{
    public LumberjackBehaviour(LegionSubject subject) : base(subject) {}
    
    public override NpcTask ChooseNextTask()
    {
        return new WanderTask(-20f, 1f, 3f);
    }
}
