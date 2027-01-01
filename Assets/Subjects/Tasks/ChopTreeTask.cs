public class ChopTreeTask : NpcTask
{
    public FellableTree Tree { get; private set; }
    
    public ChopTreeTask(FellableTree target)
    {
        Tree = target;
    }
}
